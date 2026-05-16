using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace TvtBridge.Hubs
{
    public class EventHub : Hub
    {
        public async Task SubscribeToAllDevices()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "status_updates");
        }

        public async Task UnsubscribeFromAllDevices()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "status_updates");
        }

        public async Task SubscribeToDevice(string deviceId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"device_{deviceId}");
        }

        public async Task UnsubscribeFromDevice(string deviceId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"device_{deviceId}");
        }
    }
}
