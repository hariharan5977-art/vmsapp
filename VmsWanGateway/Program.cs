using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using VmsWanGateway.Adapters;
using VmsWanGateway.Auth;
using VmsWanGateway.Background;
using VmsWanGateway.Endpoints;
using VmsWanGateway.Hubs;
using VmsWanGateway.Relay;

var builder = WebApplication.CreateBuilder(args);

// ── Windows Service support ───────────────────────────────────────
builder.Host.UseWindowsService(opt => opt.ServiceName = "VmsWanGateway");

// ── Configuration ─────────────────────────────────────────────────
var jwtConfig = builder.Configuration.GetSection("Jwt").Get<JwtConfig>()
    ?? throw new InvalidOperationException("Jwt config section is missing in appsettings.json");

if (jwtConfig.Secret.Length < 32)
    throw new InvalidOperationException("Jwt:Secret must be at least 32 characters long!");

builder.Services.AddSingleton(jwtConfig);

// ── TvtBridge HttpClient ──────────────────────────────────────────
var bridgeBase = builder.Configuration["TvtBridge:BaseUrl"] ?? "http://localhost:5001";
var bridgeTimeout = int.Parse(builder.Configuration["TvtBridge:TimeoutSeconds"] ?? "30");

builder.Services.AddHttpClient<TvtBridgeClient>(c =>
{
    c.BaseAddress = new Uri(bridgeBase);
    c.Timeout = TimeSpan.FromSeconds(bridgeTimeout);
    c.DefaultRequestHeaders.Add("X-Internal-Source", "VmsWanGateway");
});

// ── JWT Auth ─────────────────────────────────────────────────────
builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer          = jwtConfig.Issuer,
            ValidAudience        = jwtConfig.Audience,
            IssuerSigningKey     = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret)),
            ValidateLifetime     = true,
            ValidateIssuer       = true,
            ValidateAudience     = true,
            ValidateIssuerSigningKey = true,
            ClockSkew            = TimeSpan.FromSeconds(30)
        };

        // Allow JWT from ?access_token= query string (required for SignalR/WebSocket)
        opt.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"].FirstOrDefault();
                var path  = ctx.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(token) &&
                    (path.StartsWithSegments("/hubs") || path.StartsWithSegments("/wan/stream")))
                {
                    ctx.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("AdminOnly", p => p.RequireRole("admin", "Admin"));
});

// ── SignalR ───────────────────────────────────────────────────────
builder.Services.AddSignalR(opt =>
{
    opt.KeepAliveInterval     = TimeSpan.FromSeconds(15);
    opt.ClientTimeoutInterval  = TimeSpan.FromSeconds(60);
    opt.HandshakeTimeout      = TimeSpan.FromSeconds(15);
    opt.EnableDetailedErrors  = builder.Environment.IsDevelopment();
    // Allow large video frames through SignalR (default 32KB is too small for video)
    opt.MaximumReceiveMessageSize = 4 * 1024 * 1024; // 4 MB
});

// ── CORS ──────────────────────────────────────────────────────────
// WPF desktop clients send null/custom-scheme origins, so we allow any origin.
// Security is enforced via JWT authentication, not CORS.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(opt => opt.AddPolicy("WanPolicy", policy =>
{
    if (allowedOrigins.Length > 0)
        policy.WithOrigins(allowedOrigins);
    else
        policy.AllowAnyOrigin();
    policy.AllowAnyHeader()
          .AllowAnyMethod();
    // Note: AllowCredentials() cannot be combined with AllowAnyOrigin()
    if (allowedOrigins.Length > 0)
        policy.AllowCredentials();
}));


// ── Relay Layer ───────────────────────────────────────────────────
builder.Services.AddSingleton<RelaySessionStore>();
builder.Services.AddSingleton<LiveStreamRelay>();
builder.Services.AddSingleton<PlaybackRelay>();

// ── Background Workers ────────────────────────────────────────────
builder.Services.AddHostedService<AlarmForwardWorker>();
builder.Services.AddHostedService<HealthMonitorWorker>();
builder.Services.AddHostedService<SessionCleanupWorker>();

// ─────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────
app.UseCors("WanPolicy");
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});
app.UseAuthentication();
app.UseAuthorization();

// ── SignalR Hub ───────────────────────────────────────────────────
app.MapHub<VmsEventHub>("/hubs/events");

// ── REST Endpoints ────────────────────────────────────────────────
WanAuthEndpoints.Map(app);
DeviceEndpoints.Map(app);
StreamEndpoints.Map(app, app.Configuration);
PlaybackEndpoints.Map(app);
PtzEndpoints.Map(app);
UserEndpoints.Map(app);
UpdateEndpoints.Map(app);


// ── Health check (public, no auth) ───────────────────────────────
app.MapGet("/wan/health", () => Results.Ok(new
{
    status    = "ok",
    service   = "VmsWanGateway",
    timestamp = DateTime.UtcNow
}));

app.Run();
