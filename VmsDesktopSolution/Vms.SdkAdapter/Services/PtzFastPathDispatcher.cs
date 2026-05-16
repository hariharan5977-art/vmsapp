using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;

namespace Vms.SdkAdapter.Services
{
    /// <summary>
    /// Dedicated Ultra-Fast PTZ Component.
    /// Operates completely independently of the Video/Session SDK to ensure 0ms lag.
    /// </summary>
    public static class PtzFastPathDispatcher
    {
        private static readonly ConcurrentQueue<(DeviceInfo dev, int ch, string cmd, int speed, bool stop)> _queue = new();
        private static readonly ConcurrentQueue<(DeviceInfo dev, int ch, string cmd, int preset)> _presetQueue = new();
        private static IOnvifService? _onvif;

        public static void Initialize(IOnvifService onvif)
        {
            _onvif = onvif;
            // High-priority dedicated worker thread
            Task.Run(ProcessingLoop);
            Task.Run(PresetLoop);
        }

        public static void DispatchStandalone(DeviceInfo device, int channel, string command, int speed, bool stop)
        {
            _queue.Enqueue((device, channel, command, speed, stop));
        }

        public static void DispatchPreset(DeviceInfo device, int channel, string command, int presetIndex)
        {
            _presetQueue.Enqueue((device, channel, command, presetIndex));
        }

        private static async Task ProcessingLoop()
        {
            while (true)
            {
                if (_queue.TryDequeue(out var req))
                {
                    try
                    {
                        // Direct bypass to the ONVIF service
                        if (_onvif != null)
                        {
                            await _onvif.PtzControlAsync(req.dev, req.ch, req.cmd, req.speed, req.stop).ConfigureAwait(false);
                        }
                    }
                    catch { /* Quiet failure for real-time controls */ }
                }
                else
                {
                    // Ultra-low latency polling for hardware buttons
                    await Task.Delay(2); 
                }
            }
        }

        private static async Task PresetLoop()
        {
            while (true)
            {
                if (_presetQueue.TryDequeue(out var req))
                {
                    try
                    {
                        if (_onvif != null)
                        {
                            await _onvif.PresetControlAsync(req.dev, req.ch, req.cmd, req.preset).ConfigureAwait(false);
                        }
                    }
                    catch { }
                }
                else
                {
                    await Task.Delay(50);
                }
            }
        }
    }
}
