using Microsoft.AspNetCore.Mvc;
using TvtBridge.Models;
using TvtBridge.Services;
using System.Linq;
using System.Collections.Generic;
using System;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDeviceManager _deviceManager;
        private readonly ITvtDeviceService _deviceService;
        private readonly ITvtAlarmService _alarmService;

        public DashboardController(IDeviceManager deviceManager, ITvtDeviceService deviceService, ITvtAlarmService alarmService)
        {
            _deviceManager = deviceManager;
            _deviceService = deviceService;
            _alarmService = alarmService;
        }

        [HttpGet("stats")]
        public ActionResult<object> GetStats()
        {
            var devices = _deviceManager.GetAll();
            var total = devices.Count;
            // In a real scenario, we would background-check status. For now, use stored status.
            var online = devices.Count(d => d.Status == "online");
            var offline = total - online;
            var cameras = devices.Count(d => d.Type == "camera");
            var nvrs = devices.Count(d => d.Type == "nvr");

            var alarmEvents = _alarmService.GetLatestEvents(100);
            var today = DateTime.Today;
            
            return Ok(new
            {
                devices = new { total, online, offline, cameras, nvrs },
                storage = new { total = 2000000000000L, used = 1200000000000L, free = 800000000000L, percentage = 60, health = "healthy" },
                events = new { 
                    total = alarmEvents.Count, 
                    today = alarmEvents.Count(e => e.Time >= today), 
                    motion = alarmEvents.Count(e => e.AlarmType == "Motion"), 
                    alarm = alarmEvents.Count(e => e.AlarmType.Contains("Alarm")) 
                },
                notifications = new { total = alarmEvents.Count, unread = alarmEvents.Count(e => e.Status == 1), critical = 0, high = 0, medium = 0, low = 0 }
            });
        }

        [HttpGet("devices")]
        public ActionResult<object> GetDeviceStats()
        {
            var devices = _deviceManager.GetAll();
            
            var stats = new
            {
                total = devices.Count,
                online = devices.Count(d => d.Status == "online"),
                offline = devices.Count(d => d.Status == "offline"),
                cameras = devices.Count(d => d.Type == "camera"),
                nvrs = devices.Count(d => d.Type == "nvr"),
                byType = devices.GroupBy(d => d.Type).ToDictionary(g => g.Key, g => g.Count()),
                byStatus = devices.GroupBy(d => d.Status).ToDictionary(g => g.Key, g => g.Count())
            };
            
            return Ok(stats);
        }

        [HttpGet("storage")]
        public ActionResult<object> GetStorageHealth()
        {
             // Mock data for Phase 1
            return Ok(new
            {
                total = 2000000000000L,
                used = 1200000000000L,
                free = 800000000000L,
                percentage = 60,
                health = "healthy",
                disks = new[]
                {
                    new { id = 1, name = "HDD 1", total = 1000000000000L, used = 600000000000L, free = 400000000000L, percentage = 60, status = "normal" },
                    new { id = 2, name = "HDD 2", total = 1000000000000L, used = 600000000000L, free = 400000000000L, percentage = 60, status = "normal" }
                }
            });
        }

        [HttpGet("events")]
        public ActionResult<object> GetEventsCount()
        {
            var events = _alarmService.GetLatestEvents(1000);
            var today = DateTime.Today;

            return Ok(new
            {
                total = events.Count,
                today = events.Count(e => e.Time >= today),
                motion = events.Count(e => e.AlarmType == "Motion"),
                alarm = events.Count(e => e.AlarmType.Contains("Alarm")),
                tamper = events.Count(e => e.AlarmType == "Tamper"),
                lineCrossing = events.Count(e => e.AlarmType == "Tripwire"),
                intrusion = events.Count(e => e.AlarmType == "Intrusion"),
                byType = events.GroupBy(e => e.AlarmType).ToDictionary(g => g.Key, g => g.Count()),
                byDate = events.GroupBy(e => e.Time.Date).ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count())
            });
        }

        [HttpGet("notifications")]
        public ActionResult<object> GetNotificationsCount()
        {
            return Ok(new
            {
                total = 47,
                unread = 12,
                critical = 2,
                high = 5,
                medium = 3,
                low = 2,
                bySeverity = new { critical = 2, high = 5, medium = 3, low = 2 },
                recent = new[]
                {
                    new {
                        id = "1",
                        type = "Motion Detection",
                        severity = "medium",
                        message = "Motion detected in zone 1",
                        timestamp = DateTime.UtcNow.AddHours(-1),
                        read = false
                    }
                }
            });
        }
        
        [HttpGet("recent-events")]
        public ActionResult<object> GetRecentEvents([FromQuery] int limit = 10)
        {
            var events = _alarmService.GetLatestEvents(limit);
            var devices = _deviceManager.GetAll().ToDictionary(d => d.Id, d => d.Name);

            return Ok(events.Select(e => new {
                id = Guid.NewGuid().ToString(),
                deviceId = e.DeviceId,
                deviceName = devices.TryGetValue(e.DeviceId, out var name) ? name : "Unknown Device",
                channelId = e.ChannelId,
                type = e.AlarmType,
                severity = e.AlarmType switch {
                    "Motion" => "low",
                    "Tamper" => "medium",
                    "VideoLoss" => "high",
                    _ => "medium"
                },
                timestamp = e.Time,
                description = $"{e.AlarmType} detected on channel {e.ChannelId}",
                snapshot = ""
            }));
        }
    }
}
