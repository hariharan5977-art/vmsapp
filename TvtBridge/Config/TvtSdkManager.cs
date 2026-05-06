using System;
using System.Collections.Generic;
using System.Linq;
using DevSdkByCS;

namespace TvtBridge.Config
{
    /// <summary>
    /// Manages the TVR/TVT SDK lifecycle and initialization
    /// </summary>
    public class TvtSdkManager
    {
        private static bool _sdkInitialized = false;
        private readonly ILogger<TvtSdkManager> _logger;
        private readonly object _lockObj = new();

        public TvtSdkManager(ILogger<TvtSdkManager> logger)
        {
            _logger = logger;
            // Initialize(); // Moved to explicit call to avoid blocking startup
        }

        public void Initialize()
        {
            lock (_lockObj)
            {
                if (_sdkInitialized)
                {
                    _logger.LogInformation("✅ SDK already initialized");
                    return;
                }

                try
                {
                    _logger.LogInformation("🔧 Initializing TVR SDK...");
                    
                    // Enable SDK internal verbose logging BEFORE init so it captures all P2P activity
                    try {
                        string logDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? ".";
                        DevSdkHelper.NET_SDK_SetLogToFile(true, logDir, false, 0);
                        _logger.LogInformation($"✅ SDK verbose logging pre-enabled in: {logDir}");
                    } catch { }

                    bool result = DevSdkHelper.NET_SDK_Init();
                    
                    if (result)
                    {
                        // Increase stability: Set connect timeout to 30s for reliable P2P/NAT handshakes, with 5 retries
                        DevSdkHelper.NET_SDK_SetConnectTime(30000, 5);
                        // Enable auto-reconnect with 5s interval
                        DevSdkHelper.NET_SDK_SetReconnect(5000, true);

                        // Initialize TVT P2P (Autonat/P2P) networking
                        // d2020.autonat.com:7968 is the exact NAT 2.0 server shown in the NVR's NAT settings
                        try { 
                            DevSdkHelper.NET_SDK_SetNat2Addr("d2020.autonat.com", 7968); 
                            _logger.LogInformation("✅ P2P Server set to d2020.autonat.com:7968");
                        } catch (Exception ex) { 
                            _logger.LogWarning($"⚠️ Could not set NAT2 address: {ex.Message}");
                        }

                        // Enable SDK internal verbose logging to diagnose P2P connection failures
                        // logLevel: 0=ALL, 1=DEBUG, 2=INFO, 3=ERROR
                        try {
                            string logDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? ".";
                            DevSdkHelper.NET_SDK_SetLogToFile(true, logDir, false, 0);
                            _logger.LogInformation($"✅ SDK verbose logging enabled to: {logDir}");
                        } catch (Exception ex) {
                            _logger.LogWarning($"⚠️ Could not enable SDK logging: {ex.Message}");
                        }

                        _logger.LogInformation($"✅ SDK Init successful");
                        _sdkInitialized = true;
                    }
                    else
                    {
                        _logger.LogError("❌ SDK Init failed");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"❌ SDK initialization failed: {ex.Message}");
                    _logger.LogError($"Stack: {ex.StackTrace}");
                }
            }
        }

        public void Cleanup()
        {
            lock (_lockObj)
            {
                if (!_sdkInitialized) return;

                try
                {
                    _logger.LogInformation("Cleaning up TVR SDK...");
                    DevSdkHelper.NET_SDK_Cleanup();
                    _sdkInitialized = false;
                    _logger.LogInformation("TVR SDK cleanup complete");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error during SDK cleanup: {ex.Message}");
                }
            }
        }

        public bool IsInitialized => _sdkInitialized;

        private Task? _initializationTask;
        private readonly object _taskLock = new();

        public Task EnsureInitializedAsync()
        {
            if (_sdkInitialized) return Task.CompletedTask;

            lock (_taskLock)
            {
                if (_initializationTask == null)
                {
                    _logger.LogInformation("🚀 Proactively triggering SDK initialization...");
                    _initializationTask = Task.Run(() => Initialize());
                }
                return _initializationTask;
            }
        }
    }
}
