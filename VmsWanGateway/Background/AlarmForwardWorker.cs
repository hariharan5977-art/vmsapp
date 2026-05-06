using Microsoft.AspNetCore.SignalR;
using VmsWanGateway.Adapters;
using VmsWanGateway.Hubs;

namespace VmsWanGateway.Background;

public record AlarmDto(
    long SequenceId,
    string DeviceId,
    string AlarmType,
    int Channel,
    DateTime Timestamp,
    int Status);

/// <summary>
/// Background worker that polls TvtBridge for new alarms
/// and pushes them in real-time to authenticated remote clients via SignalR.
/// </summary>
public class AlarmForwardWorker : BackgroundService
{
    private readonly TvtBridgeClient _bridge;
    private readonly IHubContext<VmsEventHub> _hub;
    private readonly ILogger<AlarmForwardWorker> _logger;
    private long _lastSeenSequenceId = 0;

    public AlarmForwardWorker(
        TvtBridgeClient bridge,
        IHubContext<VmsEventHub> hub,
        ILogger<AlarmForwardWorker> logger)
    {
        _bridge = bridge;
        _hub = hub;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[AlarmForward] Worker started. Polling TvtBridge /api/alarms/since/...");

        // Wait for TvtBridge to be ready on startup
        await Task.Delay(3000, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var alarms = await _bridge.GetAsync<List<AlarmDto>>(
                    $"/api/alarms/since/{_lastSeenSequenceId}", stoppingToken);

                if (alarms != null && alarms.Count > 0)
                {
                    foreach (var alarm in alarms)
                    {
                        // Push to subscribers of this specific device
                        await _hub.Clients
                            .Group($"device:{alarm.DeviceId}")
                            .SendAsync("AlarmEvent", alarm, stoppingToken);

                        // Push to dashboard (all devices group)
                        await _hub.Clients
                            .Group("all-devices")
                            .SendAsync("AlarmEvent", alarm, stoppingToken);

                        _lastSeenSequenceId = Math.Max(_lastSeenSequenceId, alarm.SequenceId);
                        _logger.LogInformation("[AlarmForward] Pushed: type={t} device={d} ch={c}",
                            alarm.AlarmType, alarm.DeviceId, alarm.Channel);
                    }
                }
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                // Don't crash on TvtBridge downtime — just keep polling
                _logger.LogDebug("[AlarmForward] Poll skipped: {err}", ex.Message);
            }

            await Task.Delay(1000, stoppingToken);
        }

        _logger.LogInformation("[AlarmForward] Worker stopped.");
    }
}
