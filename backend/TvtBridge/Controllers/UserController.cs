using Microsoft.AspNetCore.Mvc;
using TvtBridge.Models;
using TvtBridge.Services;
using System.Collections.Generic;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserManager _userManager;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserManager userManager, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet("list")]
        public ActionResult<IEnumerable<SavedUser>> List()
        {
            return Ok(_userManager.GetAll());
        }

        [HttpPost("register")]
        public ActionResult<ApiResponse<SavedUser>> Register([FromBody] SavedUser user)
        {
            if (string.IsNullOrEmpty(user.Username))
                return BadRequest(ApiResponse<SavedUser>.Error("Username is required"));

            // Check if user exists
            var existing = _userManager.GetByUsername(user.Username);
            if (existing != null)
                return Conflict(ApiResponse<SavedUser>.Error("Username already exists"));

            _userManager.Add(user);
            _logger.LogInformation($"[User-API] Registered {user.Username} ({user.Id})");
            return Ok(ApiResponse<SavedUser>.Ok(user, "User registered successfully"));
        }

        [HttpPost("login")]
        public ActionResult<ApiResponse<SavedUser>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username))
                return BadRequest(ApiResponse<SavedUser>.Error("Username is required"));

            var user = _userManager.Authenticate(request.Username, request.Password);
            if (user == null)
            {
                _logger.LogWarning($"[User-API] Authentication failed for {request.Username}");
                return Unauthorized(ApiResponse<SavedUser>.Error("Invalid credentials"));
            }

            _logger.LogInformation($"[User-API] Authenticated {user.Username} (ID: {user.Id})");
            return Ok(ApiResponse<SavedUser>.Ok(user, "Authenticated successfully"));
        }

        [HttpDelete("{id}")]
        public ActionResult Remove(string id)
        {
            _userManager.Remove(id);
            return Ok();
        }

        [HttpPut("{id}")]
        [HttpPost("{id}")]
        [HttpPost("update/{id}")]
        [HttpPut("update/{id}")]
        public ActionResult<ApiResponse<SavedUser>> Update(string id, [FromBody] SavedUser update)
        {
            var existing = _userManager.GetById(id) ?? _userManager.GetByUsername(id);
            if (existing == null && !string.IsNullOrEmpty(update.Username))
            {
                existing = _userManager.GetByUsername(update.Username);
            }
            if (existing == null && !string.IsNullOrEmpty(update.Id))
            {
                existing = _userManager.GetById(update.Id);
            }

            if (existing == null)
            {
                existing = update;
                if (string.IsNullOrEmpty(existing.Id)) existing.Id = id;
                _userManager.Add(existing);
                return Ok(ApiResponse<SavedUser>.Ok(existing, "User registered and updated successfully"));
            }

            if (!string.IsNullOrEmpty(update.DisplayName)) existing.DisplayName = update.DisplayName;
            if (!string.IsNullOrEmpty(update.Role)) existing.Role = update.Role;
            if (!string.IsNullOrEmpty(update.Password)) existing.Password = update.Password;
            if (update.AssignedDeviceIds != null) existing.AssignedDeviceIds = update.AssignedDeviceIds;

            _userManager.Update(existing.Id, existing);
            _logger.LogInformation($"[User-API] Updated user {existing.Username} (Role: {existing.Role}, Devices: {existing.AssignedDeviceIds.Count})");
            return Ok(ApiResponse<SavedUser>.Ok(existing, "User updated successfully"));
        }

        [HttpPost("{id}/devices")]
        public ActionResult<ApiResponse<SavedUser>> AssignDevices(string id, [FromBody] List<string> deviceIds)
        {
            var existing = _userManager.GetById(id);
            if (existing == null) return NotFound(ApiResponse<SavedUser>.Error("User not found"));

            existing.AssignedDeviceIds = deviceIds ?? new List<string>();
            _userManager.Update(id, existing);
            _logger.LogInformation($"[User-API] Assigned {existing.AssignedDeviceIds.Count} devices to {existing.Username}");
            return Ok(ApiResponse<SavedUser>.Ok(existing, "Devices assigned successfully"));
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
