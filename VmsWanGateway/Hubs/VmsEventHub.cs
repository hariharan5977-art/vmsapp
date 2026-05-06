using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VmsWanGateway.Hubs;

/// <summary>
/// SignalR hub for real-time WAN event delivery.
/// Remote clients connect here to receive alarms, device status changes, and bridge health.
/// JWT is read from the "access_token" query string for WebSocket connections.
/// </summary>
[Authorize]
public class VmsEventHub : Hub
{
    private readonly ILogger<VmsEventHub> _logger;

    public VmsEventHub(ILogger<VmsEventHub> logger) => _logger = logger;

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier ?? Context.ConnectionId;
        _logger.LogInformation("[SignalR] Connected: cid={cid} userId={uid}", Context.ConnectionId, userId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("[SignalR] Disconnected: cid={cid} reason={reason}",
            Context.ConnectionId, exception?.Message ?? "clean");
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>Client subscribes to events for a specific device.</summary>
    public async Task SubscribeToDevice(string deviceId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"device:{deviceId}");
        _logger.LogDebug("[SignalR] {cid} subscribed to device:{did}", Context.ConnectionId, deviceId);
        await Clients.Caller.SendAsync("Subscribed", new { deviceId });
    }

    /// <summary>Client unsubscribes from a device.</summary>
    public async Task UnsubscribeFromDevice(string deviceId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"device:{deviceId}");
        _logger.LogDebug("[SignalR] {cid} unsubscribed from device:{did}", Context.ConnectionId, deviceId);
    }

    /// <summary>Client subscribes to all device status updates (for the dashboard).</summary>
    public async Task SubscribeToAllDevices()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "all-devices");
        _logger.LogDebug("[SignalR] {cid} subscribed to all-devices group", Context.ConnectionId);
        await Clients.Caller.SendAsync("Subscribed", new { scope = "all-devices" });
    }

    /// <summary>Ping from client to keep connection alive and confirm latency.</summary>
    public async Task Ping()
    {
        await Clients.Caller.SendAsync("Pong", new { serverTime = DateTime.UtcNow });
    }
}
