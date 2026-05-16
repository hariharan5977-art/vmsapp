using Microsoft.AspNetCore.Mvc;
using TvtBridge.Models;
using TvtBridge.Services;
using TvtBridge.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/device")]
    public class DeviceManagementController : ControllerBase
    {
        private readonly IDeviceManager _deviceManager;
        private readonly ITvtDeviceService _deviceService;
        private readonly ILogger<DeviceManagementController> _logger;
        private readonly IHubContext<EventHub> _hubContext;

        public DeviceManagementController(IDeviceManager deviceManager, ITvtDeviceService deviceService, ILogger<DeviceManagementController> logger, IHubContext<EventHub> hubContext)
        {
            _deviceManager = deviceManager;
            _deviceService = deviceService;
            _logger = logger;
            _hubContext = hubContext;
        }

        [HttpGet("list")]
        public ActionResult<IEnumerable<SavedDevice>> List([FromQuery] string? ownerId = null)
        {
            var devices = _deviceManager.GetAll(ownerId);
            // Proactively trigger background sync for all returned devices to ensure live channel lists are dynamically refreshed on application start, reload, refresh, and sync
            foreach (var dev in devices)
            {
                if (!string.IsNullOrEmpty(dev.Id))
                {
                    _ = Task.Run(async () =>
                    {
                        try {
                            await _deviceService.SyncDeviceNameAndChannelsAsync(dev.Id);
                        } catch (Exception ex) {
                            _logger.LogWarning($"[ProactiveSync] Failed for {dev.Name}: {ex.Message}");
                        }
                    });
                }
            }
            return Ok(devices);
        }

        [HttpPost("add")]
        public ActionResult<SavedDevice> Add([FromBody] SavedDevice device)
        {
            // Validate
            if (string.IsNullOrEmpty(device.IpAddress) && string.IsNullOrEmpty(device.CloudId))
                return BadRequest(ApiResponse<SavedDevice>.Error("IP Address or Cloud ID is required"));

            if (string.IsNullOrEmpty(device.Name))
                device.Name = device.IpAddress;

            // Set default owner if not provided
            device.OwnerId ??= MongoDeviceManager.AdminUserId;

            _deviceManager.Add(device);

            // Trigger sync immediately to get real names/channels
            if (!string.IsNullOrEmpty(device.Id))
            {
                // We'll fire it as a task but not await it so the response is fast, 
                // but we'll use a high-priority worker if available
                _ = Task.Run(async () =>
                {
                    await Task.Delay(500); // Wait for DB to settle
                    await _deviceService.SyncDeviceNameAndChannelsAsync(device.Id);
                });
            }

            return Ok(device);
        }

        [HttpDelete("{id}")]
        public ActionResult Remove(string id)
        {
            _deviceManager.Remove(id);
            return Ok();
        }

        [HttpGet("{id}")]
        public ActionResult<SavedDevice> Get(string id)
        {
            var device = _deviceManager.GetById(id);
            if (device == null) return NotFound();
            return Ok(device);
        }

        [HttpPut("{id}")]
        public ActionResult Update(string id, [FromBody] System.Text.Json.Nodes.JsonNode? input)
        {
            if (input == null) return BadRequest("Update data is required");
            _logger.LogInformation($"[UpdateDev] Received update for ID={id}: {input.ToJsonString()}");

            var existing = _deviceManager.GetById(id);
            if (existing == null)
            {
                _logger.LogWarning($"[UpdateDev] Device {id} not found");
                return NotFound();
            }

            // Update fields based on input json nodes

            if (input["name"] != null) existing.Name = input["name"]!.GetValue<string>();
            if (input["ipAddress"] != null) 
            {
                string newIp = input["ipAddress"]!.GetValue<string>();
                if (existing.IpAddress != newIp) { existing.IpAddress = newIp; }
            }
            if (input["port"] != null) 
            {
                int newPort = input["port"]!.GetValue<int>();
                if (existing.Port != newPort) { existing.Port = newPort; }
            }
            if (input["username"] != null) 
            {
                string newUser = input["username"]!.GetValue<string>();
                if (existing.Username != newUser) { existing.Username = newUser; }
            }
            if (input["password"] != null) 
            {
                string newPass = input["password"]!.GetValue<string>();
                if (existing.Password != newPass && newPass != "****") { existing.Password = newPass; }
            }
            if (input["cloudId"] != null) existing.CloudId = input["cloudId"]!.GetValue<string>();

            if (input["ipAddress"] != null) existing.IpAddress = input["ipAddress"]!.GetValue<string>();
            if (input["connectionMode"] != null) existing.ConnectionMode = input["connectionMode"]!.GetValue<string>();

            // AUTO-FIX: If it has a CloudId and we are using the P2P gateway, it MUST be 'p2p' mode
            if (!string.IsNullOrEmpty(existing.CloudId) && 
                (string.IsNullOrEmpty(existing.IpAddress) || existing.IpAddress == "p2p.tvt.com" || existing.ConnectionMode == "lan"))
            {
                _logger.LogInformation($"[UpdateDev] Auto-correcting {existing.Name} to P2P mode based on CloudId presence.");
                existing.ConnectionMode = "p2p";
                if (string.IsNullOrEmpty(existing.IpAddress)) existing.IpAddress = "p2p.tvt.com";
            }

            if (input["channels"] != null) existing.Channels = input["channels"]!.GetValue<int>();
            if (input["type"] != null) existing.Type = input["type"]!.GetValue<string>();

            // Map channelsList if provided in the update body
            if (input["channelsList"] != null && input["channelsList"] is System.Text.Json.Nodes.JsonArray chanArray)
            {
                try {
                    var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    existing.ChannelsList = System.Text.Json.JsonSerializer.Deserialize<List<ChannelInfo>>(chanArray.ToJsonString(), options);
                } catch (Exception ex) { _logger.LogWarning($"[UpdateDev] Failed to parse channelsList: {ex.Message}"); }
            }

            // Map whitelistedChannelIndices if provided
            if (input["whitelistedChannelIndices"] != null && input["whitelistedChannelIndices"] is System.Text.Json.Nodes.JsonArray whitelistArray)
            {
                try {
                    var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    existing.WhitelistedChannelIndices = System.Text.Json.JsonSerializer.Deserialize<List<int>>(whitelistArray.ToJsonString(), options) ?? new List<int>();
                } catch (Exception ex) { _logger.LogWarning($"[UpdateDev] Failed to parse whitelistedChannelIndices: {ex.Message}"); }
            }

            _logger.LogInformation($"[UpdateDev] Saving to database: {existing.Name} ({existing.IpAddress}) [Sync Triggered]");
            _deviceManager.Update(id, existing);

            // ALWAYS trigger a background sync after a manual update to ensure 
            // the database 'channelsList' matches the actual hardware status.
            _ = Task.Run(async () => {
                try {
                    await Task.Delay(2000);
                    await _deviceService.SyncDeviceNameAndChannelsAsync(id);
                } catch (Exception ex) {
                    _logger.LogError(ex, $"[UpdateDev] Post-update sync failed for {id}");
                }
            });

            return Ok(existing);
        }

        [HttpPost("{id}/sync")]
        public async Task<ActionResult> Sync(string id)
        {
            var success = await _deviceService.SyncDeviceNameAndChannelsAsync(id);
            if (!success) return StatusCode(500, "Failed to sync device metadata");
            return Ok();
        }

        [HttpGet("{id}/channels")]
        public ActionResult<IEnumerable<ChannelInfo>> GetChannels(string id)
        {
            var device = _deviceManager.GetById(id);
            if (device == null) return NotFound();

            // If device has cached channels, return them. 
            // Also, could trigger background sync if empty
            return Ok(device.ChannelsList ?? new List<ChannelInfo>());
        }
        [HttpPost("update-status")]
        public ActionResult UpdateStatus([FromBody] StatusUpdateRequest request)
        {
            if (string.IsNullOrEmpty(request.DeviceId) || string.IsNullOrEmpty(request.Status))
                return BadRequest("DeviceId and Status are required");

            _deviceManager.UpdateStatus(request.DeviceId, request.Status);

            // BROADCAST TO SIGNALR CLIENTS
            _ = _hubContext.Clients.Group("status_updates").SendAsync("DeviceStatusChange", new { DeviceId = request.DeviceId, Status = request.Status });
            _ = _hubContext.Clients.Group($"device_{request.DeviceId}").SendAsync("DeviceStatusChange", new { DeviceId = request.DeviceId, Status = request.Status });

            return Ok();
        }

        public class StatusUpdateRequest
        {
            public string DeviceId { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }
    }
}
