using TvtBridge.Services;
using TvtBridge.Config;
using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

// Enable DPI Awareness so SetWindowPos uses physical pixels instead of OS virtualized pixels
try { NativeMethods.SetProcessDPIAware(); } catch {}

// Log to file in addition to console (do NOT redirect Console.SetOut - it breaks bridge process detection)
try {
    var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bridge_debug.log");
    Console.Error.WriteLine($"[LOG_PATH] {logPath}");
    var fs = new FileStream(logPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
    var writer = new StreamWriter(fs) { AutoFlush = true };
    Console.SetOut(new TeeTextWriter(Console.Out, writer));
    Console.WriteLine($"\n[Bridge Log Resume] {DateTime.Now}");
} catch {}

// --- DIAGNOSTICS: DLL LOAD TEST ---
try {
    Console.WriteLine("--- DIAGNOSTICS: DLL LOAD TEST ---");
    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
    Console.WriteLine($"Base Directory: {baseDir}");
    
    string[] dllsToTest = {
        "vcruntime140.dll",
        "vcruntime140_1.dll",
        "msvcp140.dll",
        "msvcp140_1.dll",
        "msvcp140_2.dll",
        "msvcp140_atomic_wait.dll",
        "concrt140.dll",
        "vccorlib140.dll",
        "msvcr100.dll",
        "msvcp100.dll",
        "opengl32.dll",
        "glu32.dll",
        "ddraw.dll",
        "gdiplus.dll",
        "msimg32.dll",
        "oleacc.dll",
        "oledlg.dll",
        "uxtheme.dll",
        "winspool.drv",
        "SDL2.dll",
        "glew32.dll",
        "glut64.dll",
        "OpensslSDK.dll",
        "ShareLib.dll",
        "Network.dll",
        "NatClientSDK.dll",
        "VADecoder.dll",
        "VideoDisplaySDK.dll",
        "DVR_NET_SDK.dll"
    };

    foreach (var dllName in dllsToTest) {
        string targetDll = Path.Combine(baseDir, dllName);
        if (File.Exists(targetDll)) {
            IntPtr handle = NativeMethods.LoadLibrary(targetDll);
            if (handle != IntPtr.Zero) {
                Console.WriteLine($"✅ LoadLibrary SUCCESS for {dllName}");
                NativeMethods.FreeLibrary(handle);
            } else {
                int err = Marshal.GetLastWin32Error();
                Console.WriteLine($"❌ LoadLibrary FAILED for {dllName}. Win32 Error = {err}");
            }
        } else {
            Console.WriteLine($"⚠️ File does NOT exist: {dllName}");
        }
    }
    Console.WriteLine("----------------------------------");
} catch (Exception ex) {
    Console.WriteLine($"Fatal exception in diagnostics: {ex.Message}");
}



// Global Heartbeat Monitoring
_ = Task.Run(async () => {
    while(true) {
        Console.Error.WriteLine($"[HEARTBEAT] {DateTime.Now}");
        await Task.Delay(10000);
    }
});


// Configure Kestrel to listen on port 5001
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5001); // Standard for network and local dev
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVMS", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add services
builder.Services.AddSingleton<ITvtAlarmService, TvtAlarmService>();
builder.Services.AddSingleton<ITvtDeviceService, TvtDeviceService>();
builder.Services.AddSingleton<ITvtPtzService, TvtPtzService>();
builder.Services.AddSingleton<ITvtRecordingService, TvtRecordingService>();
builder.Services.AddSingleton<ITvtPlaybackService, TvtPlaybackService>();
builder.Services.AddSingleton<ITvtConfigService, TvtConfigService>();
builder.Services.AddSingleton<ITvtLiveStreamService, TvtLiveStreamService>();
builder.Services.AddSingleton<IDeviceManager, MongoDeviceManager>();
builder.Services.AddSingleton<IUserManager, MongoUserManager>();
builder.Services.AddSingleton<TvtSdkManager>();
builder.Services.AddSingleton<IOnvifService, OnvifService>();
builder.Services.AddSingleton<IWindowService, WindowService>();
builder.Services.AddSingleton<IAudioCaptureService, AudioCaptureService>();
builder.Services.AddSingleton<ITvtTalkService, TvtTalkService>();
builder.Services.AddSingleton<ISdkSessionManager, SdkSessionManager>();
builder.Services.AddSingleton<INatDeviceService, NatDeviceService>();
builder.Services.AddSingleton<ITvtRemoteStreamService, TvtRemoteStreamService>();

// Video Stack (Core handles its own decoding/rendering via native DLLs)
builder.Services.AddTransient<INativePlayerCore, NativePlayerCore>();

// Add controllers
builder.Services.AddControllers();

// Add SignalR
builder.Services.AddSignalR();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TVR NVR Bridge API",
        Version = "v1.0",
        Description = "REST API bridge for TVT NVR/DVR device access"
    });
});

var app = builder.Build();

// 1. Global Audit Middleware (TOP)
app.Use(async (context, next) => {
    string body = "";
    if (context.Request.ContentLength > 0)
    {
        context.Request.EnableBuffering();
        using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;
    }
    
    var logBody = body;
    try {
        if (!string.IsNullOrEmpty(logBody) && logBody.Contains("\"password\"", StringComparison.OrdinalIgnoreCase))
        {
            logBody = System.Text.RegularExpressions.Regex.Replace(logBody, "\"password\":\\s*\"[^\"]*\"", "\"password\":\"****\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            logBody = System.Text.RegularExpressions.Regex.Replace(logBody, "\"pwd\":\\s*\"[^\"]*\"", "\"pwd\":\"****\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    } catch {}

    Console.WriteLine($"[HTTP] {context.Request.Method} {context.Request.Path}{context.Request.QueryString} {logBody}");
    await next();
});


// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. Enable WebSockets EARLY
var webSocketOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2)
};
app.UseWebSockets(webSocketOptions);
app.UseMiddleware<TvtBridge.Middleware.StreamingWebSocketMiddleware>();

// 3. Routing & Rest
app.UseRouting();
app.UseCors("AllowVMS");
app.UseAuthorization();

// Simple health endpoint — polled by Electron to know bridge is ready
app.MapGet("/health", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }));

app.MapControllers();

// Add Event Hub
app.MapHub<TvtBridge.Hubs.EventHub>("/hubs/events");

// Initialize Native Decoding Engine
_ = Task.Run(() => {
    try {
        int initResult = TvtBridge.Sdk.NativePlayerSDK.VA_Dec_Init();
        Console.WriteLine($"[NATIVE-INIT] VA_Dec_Init returned: {initResult}");
        TvtBridge.Sdk.NativePlayerSDK.DISPLAY_Init();
        Console.WriteLine("✅ Native Decoding Engine Initialized");
    } catch (Exception ex) {
        Console.WriteLine($"❌ Failed to init native engine: {ex.Message}\n{ex.StackTrace}");
    }
});

// Initialize SDK on startup
var sdkManager = app.Services.GetRequiredService<TvtSdkManager>();
try
{
    sdkManager.Initialize();
    Console.WriteLine("✅ TVR SDK initialized successfully");
    
    // Initialize Alarm Service AFTER SDK is ready
    var alarmService = app.Services.GetRequiredService<ITvtAlarmService>();
    alarmService.Initialize();

    // Trigger immediate background device maintenance and session pooling
    _ = app.Services.GetRequiredService<ITvtDeviceService>();
    Console.WriteLine("✅ Device background maintenance worker started");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Failed to initialize TVR SDK: {ex.Message}");
}
// Graceful shutdown
app.Lifetime.ApplicationStopping.Register(() =>
{
    try
    {
        sdkManager.Cleanup();
        Console.WriteLine("✅ TVR SDK cleanup complete");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Error during SDK cleanup: {ex.Message}");
    }
});

    Console.WriteLine($"🚀 Starting web server on http://localhost:5001");
    Console.WriteLine($"📚 Swagger UI available at: http://localhost:5001/swagger");
    
    // Pure SDK callback streaming — no FFmpeg needed.


try
{
    app.Run();
    Console.WriteLine("⚠️ App.Run() completed - server stopped");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Fatal error: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    throw;
}

public static partial class NativeMethods {
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetProcessDPIAware();

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
    public static extern IntPtr LoadLibrary(string lpFileName);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool FreeLibrary(IntPtr hModule);
}

/// <summary>Writes to two TextWriters simultaneously (tee pattern).</summary>
public class TeeTextWriter : TextWriter
{
    private readonly TextWriter _a, _b;
    public TeeTextWriter(TextWriter a, TextWriter b) { _a = a; _b = b; }
    public override System.Text.Encoding Encoding => _a.Encoding;
    public override void Write(char value) { _a.Write(value); _b.Write(value); }
    public override void Write(string? value) { _a.Write(value); _b.Write(value); }
    public override void WriteLine(string? value) { _a.WriteLine(value); _b.WriteLine(value); }
    public override void Flush() { _a.Flush(); _b.Flush(); }
}
