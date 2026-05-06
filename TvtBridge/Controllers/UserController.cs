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

        [HttpGet("{id}")]
        public ActionResult<SavedUser> Get(string id)
        {
            var user = _userManager.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
