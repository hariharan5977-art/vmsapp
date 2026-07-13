using System.Threading.Tasks;

namespace Vms.Desktop.Services
{
    public interface IAuthenticationService
    {
        Task<(Vms.Desktop.Models.SavedUser? User, string? ErrorMessage)> LoginAsync(string username, string password, string server);
        Task<bool> ValidateTokenAsync(string token);
        Task LogoutAsync();
    }

    public class BridgeAuthenticationService : IAuthenticationService
    {
        public ApiService? AuthenticatedApi { get; private set; }

        public async Task<(Vms.Desktop.Models.SavedUser? User, string? ErrorMessage)> LoginAsync(string username, string password, string server)
        {
            bool isLocalhost = string.IsNullOrEmpty(server) || 
                               server.Equals("localhost", StringComparison.OrdinalIgnoreCase) || 
                               server.Equals("127.0.0.1") || 
                               server.Equals("::1");

            var api = new ApiService(server);
            if (!isLocalhost)
            {
                string host = server;
                if (!host.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
                    !host.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    host = $"http://{host}";
                }
                host = host.TrimEnd('/');

                ApiService.RemoteGatewayBase = $"{host}/wan/";
                ApiService.RemoteHubBase = $"{host}/hubs/events";

                bool remoteSuccess = await api.SetRemoteMode(username, password);
                if (remoteSuccess)
                {
                    AuthenticatedApi = api;
                    return (new Vms.Desktop.Models.SavedUser 
                    { 
                        Id = "remote", 
                        Username = username, 
                        DisplayName = username,
                        Role = "Admin"
                    }, null);
                }
                
                return (null, "Failed to connect to VMS remote gateway. Please check address and credentials.");
            }
            else
            {
                // Proceed with local bridge login ONLY if intentionally local
                var res = await api.LoginUser(username, password);
                if (res.User != null)
                {
                    AuthenticatedApi = api;
                }
                return res;
            }
        }

        public Task<bool> ValidateTokenAsync(string token) => Task.FromResult(false);
        public Task LogoutAsync() => Task.CompletedTask;
    }

    public class MockAuthenticationService : IAuthenticationService
    {
        public async Task<(Vms.Desktop.Models.SavedUser? User, string? ErrorMessage)> LoginAsync(string username, string password, string server)
        {
            // Simulate network latency for professional feel
            await Task.Delay(1200);

            // Accept both mock 'admin' and real 'admin123' for smooth dev experience
            if (username.ToLower() == "admin" && (password == "admin" || password == "admin123" || password == "123456"))
            {
                return (new Vms.Desktop.Models.SavedUser 
                { 
                    Id = "69020ca5e480f349e9c13b3f", 
                    Username = username, 
                    DisplayName = "Enterprise Administrator",
                    Role = "Admin"
                }, null);
            }
            
            return (null, "Invalid username or password");
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            await Task.Delay(500);
            return false;
        }

        public Task LogoutAsync() => Task.CompletedTask;
    }
}
