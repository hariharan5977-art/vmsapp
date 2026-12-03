using TvtBridge.Models;
using DevSdkByCS;
using Microsoft.Extensions.Logging;
using TvtBridge.Helpers;

namespace TvtBridge.Services
{
    /// <summary>
    /// PTZ (Pan-Tilt-Zoom) control service interface
    /// </summary>
    public interface ITvtPtzService
    {
        Task<(bool Success, string Message)> ControlPtzAsync(string sessionId, int channelId, 
            PtzCommand command, int speed = 5, int? presetId = null);
        
        Task<(bool Success, List<string> Presets, string Message)> GetPresetsAsync(string sessionId, int channelId);
    }

    public class TvtPtzService : ITvtPtzService
    {
        private readonly ILogger<TvtPtzService> _logger;
        private readonly Config.TvtSdkManager _sdkManager;
        private readonly ITvtDeviceService _deviceService;
        private readonly IOnvifService _onvifService;

        public TvtPtzService(ILogger<TvtPtzService> logger, 
            Config.TvtSdkManager sdkManager, 
            ITvtDeviceService deviceService,
            IOnvifService onvifService)
        {
            _logger = logger;
            _sdkManager = sdkManager;
            _deviceService = deviceService;
            _onvifService = onvifService;
        }

        public async Task<(bool Success, string Message)> ControlPtzAsync(string sessionId, int channelId,
            PtzCommand command, int speed = 5, int? presetId = null)
        {
            try
            {
                _logger.LogInformation($"PTZ control: {command} on channel {channelId}, speed {speed}");
                
                // Get session info
                var session = _deviceService.GetSessionInfo(sessionId);
                if (session == null)
                    return (false, "Invalid session ID");

                // Check if standalone camera (IPC)
                bool isStandalone = session.DeviceType?.ToLower().Contains("camera") == true || 
                                   session.DeviceType?.ToLower().Contains("ipc") == true;

                var sw = System.Diagnostics.Stopwatch.StartNew();
                
                // Movement commands (Up, Down, Left, Right, Zoom, Focus) are time-sensitive.
                // We dispatch them to the SDK and return success immediately to the controller
                // to minimize the HTTP request-response round-trip delay.
                bool isMovement = command != PtzCommand.PresetSet && 
                                 command != PtzCommand.PresetGoto && 
                                 command != PtzCommand.PresetDelete;

                if (isMovement)
                {
                    // Fire-and-forget SDK call with logging
                    _ = Task.Run(() =>
                    {
                        int userId = (int)session.Handle;
                        PTZ_CMD_TYPE ptzCmd = MapToSdkCmd(command);
                        bool result;
                        
                        if (isStandalone || session.ChannelCount <= 1)
                            result = DevSdkHelper.NET_SDK_PTZControl(userId, (int)ptzCmd, speed);
                        else
                            result = DevSdkHelper.NET_SDK_PTZControl_Other(userId, channelId, (int)ptzCmd, speed);
                            
                        _logger.LogDebug($"[PTZ_ASYNC] {command} sent to {session.IpAddress}. Success: {result}");
                    });

                    return (true, "Command dispatched");
                }

                // Blocking call for Preset operations to ensure they are confirmed
                bool sdkSuccess = await Task.Run(() =>
                {
                    int userId = (int)session.Handle;
                    PTZ_CMD_TYPE ptzCmd = MapToSdkCmd(command);
                    if (!presetId.HasValue) return false;
                    return DevSdkHelper.NET_SDK_PTZPreset(userId, (int)ptzCmd, presetId.Value);
                });

                sw.Stop();
                _logger.LogInformation($"[PTZ] Preset command '{command}' took {sw.ElapsedMilliseconds}ms. Success: {sdkSuccess}");
                return sdkSuccess ? (true, "Preset command sent") : (false, "Preset command failed");
            }
            catch (Exception ex)
            {
                _logger.LogError($"PTZ Error: {ex.Message}");
                return (false, ex.Message);
            }
        }

        private string MapToOnvifCmd(PtzCommand cmd)
        {
            return cmd switch
            {
                PtzCommand.Up => "UP",
                PtzCommand.Down => "DOWN",
                PtzCommand.Left => "LEFT",
                PtzCommand.Right => "RIGHT",
                PtzCommand.ZoomIn => "ZOOMIN",
                PtzCommand.ZoomOut => "ZOOMOUT",
                _ => ""
            };
        }

        private PTZ_CMD_TYPE MapToSdkCmd(PtzCommand cmd)
        {
            return cmd switch
            {
                PtzCommand.Up => PTZ_CMD_TYPE.PTZ_CMD_UP,
                PtzCommand.Down => PTZ_CMD_TYPE.PTZ_CMD_DOWN,
                PtzCommand.Left => PTZ_CMD_TYPE.PTZ_CMD_LEFT,
                PtzCommand.Right => PTZ_CMD_TYPE.PTZ_CMD_RIGHT,
                PtzCommand.ZoomIn => PTZ_CMD_TYPE.PTZ_CMD_ZOOM_IN,
                PtzCommand.ZoomOut => PTZ_CMD_TYPE.PTZ_CMD_ZOOM_OUT,
                PtzCommand.FocusNear => PTZ_CMD_TYPE.PTZ_CMD_NEAR,
                PtzCommand.FocusFar => PTZ_CMD_TYPE.PTZ_CMD_FAR,
                PtzCommand.IrisOpen => PTZ_CMD_TYPE.PTZ_CMD_IRIS_OPEN,
                PtzCommand.IrisClose => PTZ_CMD_TYPE.PTZ_CMD_IRIS_CLOSE,
                PtzCommand.Stop => PTZ_CMD_TYPE.PTZ_CMD_STOP,
                PtzCommand.PresetSet => PTZ_CMD_TYPE.PTZ_CMD_PRESET_SET,
                PtzCommand.PresetGoto => PTZ_CMD_TYPE.PTZ_CMD_PRESET_GO,
                PtzCommand.PresetDelete => PTZ_CMD_TYPE.PTZ_CMD_PRESET_DEL,
                _ => PTZ_CMD_TYPE.PTZ_CMD_STOP
            };
        }

        public async Task<(bool Success, List<string> Presets, string Message)> GetPresetsAsync(string sessionId, int channelId)
        {
            // Placeholder
            return await Task.FromResult((true, new List<string>(), "OK"));
        }
    }
}
