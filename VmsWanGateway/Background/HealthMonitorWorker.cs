using Microsoft.AspNetCore.SignalR;
using VmsWanGateway.Adapters;
using VmsWanGateway.Hubs;

namespace VmsWanGateway.Background;

/// <summary>
/// Polls TvtBridge device status every 10 seconds and pushes online/offline
/// changes to all remote clients over SignalR.
/// Also monitors TvtBridge itself and broadcasts bridge health state.
/// </summary>
public class HealthMonitorWorker : BackgroundService
{
    private readonly TvtBridgeClient _bridge;
    private readonly IHubContext<VmsEventHub> _hub;
    private readonly ILogger<HealthMonitorWorker> _logger;
    private bool _lastBridgeAlive = true;
    private readonly Dictionary<string, string> _lastDeviceStatus = new();

    public HealthMonitorWorker(
        TvtBridgeClient bridge,
        IHubContext<VmsEventHub> hub,
        ILogger<HealthMonitorWorker> logger)
    {
        _bridge = bridge;
        _hub = hub;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[HealthMonitor] Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckBridgeHealthAsync(stoppingToken);
            await CheckDeviceStatusAsync(stoppingToken);
            await Task.Delay(10_000, stoppingToken);
        }

        _logger.LogInformation("[HealthMonitor] Worker stopped.");
    }

    private async Task CheckBridgeHealthAsync(CancellationToken ct)
    {
        bool alive = await _bridge.IsAliveAsync(ct);

        if (alive != _lastBridgeAlive)
        {
            _lastBridgeAlive = alive;
            var statusMsg = alive ? "BridgeOnline" : "BridgeOffline";
            _logger.LogInformation("[HealthMonitor] TvtBridge status changed: {s}", statusMsg);

            await _hub.Clients.All.SendAsync("BridgeStatus",
                new { online = alive, timestamp = DateTime.UtcNow }, ct);
        }
    }

    private async Task CheckDeviceStatusAsync(CancellationToken ct)
    {
        if (!_lastBridgeAlive) return;

        try
        {
            var devices = await _bridge.GetAsync<List<DeviceStatusDto>>("/api/device/list", ct);
            if (devices == null) return;

            foreach (var device in devices)
            {
                if (!_lastDeviceStatus.TryGetValue(device.Id, out var prevStatus)
                    || prevStatus != device.Status)
                {
                    _lastDeviceStatus[device.Id] = device.Status;
                    _logger.LogInformation("[HealthMonitor] Device {id} status: {s}", device.Id, device.Status);

                    // Notify subscribers of this specific device
                    await _hub.Clients.Group($"device:{device.Id}")
                        .SendAsync("DeviceStatusChange",
                            new { deviceId = device.Id, status = device.Status, timestamp = DateTime.UtcNow }, ct);

                    // Also notify all-devices dashboard group
                    await _hub.Clients.Group("all-devices")
                        .SendAsync("DeviceStatusChange",
                            new { deviceId = device.Id, status = device.Status, timestamp = DateTime.UtcNow }, ct);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug("[HealthMonitor] Device status poll failed: {err}", ex.Message);
        }
    }
}

public record DeviceStatusDto(string Id, string Name, string Status, string IpAddress);
