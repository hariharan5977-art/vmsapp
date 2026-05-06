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
        public async Task<(Vms.Desktop.Models.SavedUser? User, string? ErrorMessage)> LoginAsync(string username, string password, string server)
        {
            var api = new ApiService(server);
            return await api.LoginUser(username, password);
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
