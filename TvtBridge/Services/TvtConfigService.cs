using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevSdkByCS;
using Microsoft.Extensions.Logging;

namespace TvtBridge.Services
{
    public class TvtConfigService : ITvtConfigService
    {
        private readonly ILogger<TvtConfigService> _logger;

        public TvtConfigService(ILogger<TvtConfigService> logger)
        {
            _logger = logger;
        }

        public Task<T> GetConfigAsync<T>(int userId, int channel, DD_CONFIG_ITEM_ID command) where T : struct
        {
            return Task.Run(() =>
            {
                var size = (uint)Marshal.SizeOf(typeof(T));
                var ptr = Marshal.AllocHGlobal((int)size);
                try
                {
                    // Initialize memory to zero safe
                    // Marshal.StructureToPtr(new T(), ptr, false); // Optional init

                    int bytesReturned = 0;
                    // For some commands, SDK expects initialized size in the struct?
                    // Typically SDK fills it. 
                    
                    // We need to set iSize if the struct has it.
                    // But we can't easily access fields of generic T without reflection or interface.
                    // Most TVT structs have iSize as first member. 
                    // Let's assume for now we don't need to pre-fill it for GET, or SDK handles it.
                    // Actually, usually user must allocate buffer (we did) and SDK fills it.
                    
                    bool result = DevSdkHelper.NET_SDK_GetDVRConfig(
                        userId,
                        (uint)command,
                        channel,
                        ptr,
                        (int)size,
                        ref bytesReturned,
                        false // bDefautlConfig
                    );

                    if (!result)
                    {
                        _logger.LogError($"NET_SDK_GetDVRConfig failed for command {command}, channel {channel}");
                        throw new InvalidOperationException("Failed to get configuration from device.");
                    }

                    return Marshal.PtrToStructure<T>(ptr);
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            });
        }

        public Task SetConfigAsync<T>(int userId, int channel, DD_CONFIG_ITEM_ID command, T config) where T : struct
        {
            return Task.Run(() =>
            {
                var size = (uint)Marshal.SizeOf(typeof(T));
                var ptr = Marshal.AllocHGlobal((int)size);
                try
                {
                    Marshal.StructureToPtr(config, ptr, false);

                    // Ensure iSize is set correctly? 
                    // Ideally the caller sets it in 'config'. 
                    // If T has iSize, we expect it to be populated.

                    bool result = DevSdkHelper.NET_SDK_SetDVRConfig(
                        userId,
                        (uint)command,
                        channel,
                        ptr,
                        (int)size
                    );

                    if (!result)
                    {
                        _logger.LogError($"NET_SDK_SetDVRConfig failed for command {command}, channel {channel}");
                        throw new InvalidOperationException("Failed to set configuration to device.");
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            });
        }
    }
}
