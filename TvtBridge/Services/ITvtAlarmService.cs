using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public record AlarmEvent(
        long SequenceId,
        string DeviceId,
        int ChannelId,
        string AlarmType,
        DateTime Time,
        int Status);

    public interface ITvtAlarmService
    {
        void Initialize();
        List<AlarmEvent> GetLatestEvents(int count = 50);
        List<AlarmEvent> GetSince(long sequenceId);
        void StartListening(long userHandle, string deviceId);
        void StopListening(long userHandle);
        void StopListening(int alarmHandle);
    }

    public class TvtAlarmService : ITvtAlarmService
    {
        private readonly ILogger<TvtAlarmService> _logger;
        private readonly ConcurrentQueue<AlarmEvent> _events = new();
        private readonly ConcurrentDictionary<long, string> _handleToDevice = new();
        private NET_MESSAGE_CALLBACK_EX? _alarmCallback;
        private bool _initialized = false;
        private long _sequenceCounter = 0;

        public TvtAlarmService(ILogger<TvtAlarmService> logger)
        {
            _logger = logger;
        }

        public void Initialize()
        {
            if (_initialized) return;

            _alarmCallback = new NET_MESSAGE_CALLBACK_EX(OnAlarmMessage);
            bool success = DevSdkHelper.NET_SDK_SetDVRMessageCallBackEx(_alarmCallback, IntPtr.Zero);
            
            if (success)
            {
                _logger.LogInformation("✅ SDK Global Alarm Callback registered.");
                _initialized = true;
            }
            else
            {
                _logger.LogError("❌ Failed to register SDK Global Alarm Callback.");
            }
        }

        private readonly ConcurrentDictionary<long, int> _userToAlarmHandle = new();

        public void StartListening(long userHandle, string deviceId)
        {
            int userId = (int)userHandle;
            _handleToDevice[userId] = deviceId;
            
            // Avoid duplicate setup for same user handle (pool reuse)
            if (_userToAlarmHandle.ContainsKey(userId)) 
            {
                _logger.LogInformation($"[Alarms] Already listening for user {userId}, reusing handle.");
                return;
            }

            int alarmHandle = DevSdkHelper.NET_SDK_SetupAlarmChan(userId);
            if (alarmHandle > 0)
            {
                _userToAlarmHandle[userId] = alarmHandle;
                _logger.LogInformation($"[Alarms] Started listening for device {deviceId} (AlarmHandle: {alarmHandle})");
            }
            else
            {
                _logger.LogWarning($"[Alarms] Failed to setup alarm channel for {deviceId}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");
            }
        }

        public void StopListening(long userHandle)
        {
            if (_userToAlarmHandle.TryRemove(userHandle, out var alarmHandle))
            {
                DevSdkHelper.NET_SDK_CloseAlarmChan(alarmHandle);
                _logger.LogInformation($"[Alarms] Stopped listening for handle {alarmHandle}");
            }
        }

        public void StopListening(int alarmHandle) // Keep for compatibility
        {
            DevSdkHelper.NET_SDK_CloseAlarmChan(alarmHandle);
        }

        public List<AlarmEvent> GetLatestEvents(int count = 50)
        {
            return _events.Reverse().Take(count).ToList();
        }

        public List<AlarmEvent> GetSince(long sequenceId)
        {
            return _events.Where(e => e.SequenceId > sequenceId).OrderBy(e => e.SequenceId).ToList();
        }

        private void OnAlarmMessage(int lCommand, int lUserID, IntPtr pBuf, uint dwBufLen, IntPtr pUser)
        {
            try
            {
                // lCommand is NET_SDK_DEVICE_MSG_TYPE
                if (lCommand == (int)NET_SDK_DEVICE_MSG_TYPE.NET_SDK_ALARM)
                {
                    var alarmInfo = Marshal.PtrToStructure<NET_SDK_ALARMINFO_EX>(pBuf);
                    
                    string deviceId = _handleToDevice.TryGetValue(lUserID, out var d) ? d : lUserID.ToString();
                    
                    string typeStr = alarmInfo.dwAlarmType switch
                    {
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_MOTION => "Motion",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_SENSOR => "Sensor",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_VLOSS => "VideoLoss",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_TAMPER => "Tamper",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_PEA_TRIPWIRE => "Tripwire",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_PEA_PERIMETER => "Intrusion",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_VFD => "FaceDetection",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_PVD => "Parking",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_LOITER => "Loitering",
                        (uint)NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_ASD => "AudioAnomaly",
                        _ => $"Alarm_{alarmInfo.dwAlarmType}"
                    };

                    // For IPCs, a "Tripwire" or "Intrusion" event is often used in place of standard Motion
                    // if smart detection is enabled. We log them with high priority.
                    var seq = System.Threading.Interlocked.Increment(ref _sequenceCounter);
                    var evt = new AlarmEvent(
                        seq,
                        deviceId,
                        (int)alarmInfo.dwChannel,
                        typeStr,
                        DateTime.Now,
                        (int)alarmInfo.status
                    );

                    _events.Enqueue(evt);
                    if (_events.Count > 1000) _events.TryDequeue(out _);

                    // High visibility log for debugging standalone camera notifications
                    _logger.LogInformation($"[Alarm] {evt.AlarmType} triggered on Ch {evt.ChannelId} (DeviceId: {evt.DeviceId}) Status: {evt.Status}");
                }
                else if (lCommand == (int)NET_SDK_DEVICE_MSG_TYPE.NET_SDK_IVM_RULE)
                {
                    // Handle Smart/Intelligent events if they come through the IVM path
                    var ivmInfo = Marshal.PtrToStructure<NET_SDK_IVM_STATUS_INFO>(pBuf);
                    string deviceId = _handleToDevice.TryGetValue(lUserID, out var d) ? d : lUserID.ToString();

                    var seq2 = System.Threading.Interlocked.Increment(ref _sequenceCounter);
                    var evt = new AlarmEvent(
                        seq2,
                        deviceId,
                        (int)ivmInfo.dwChannel,
                        $"SmartEvent_{ivmInfo.dwAlarmType}",
                        DateTime.Now,
                        1
                    );
                    _events.Enqueue(evt);
                    _logger.LogInformation($"[Alarm-IVM] {evt.AlarmType} on Ch {evt.ChannelId} for DeviceId: {evt.DeviceId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"[AlarmCallback] Error parsing message (Cmd={lCommand}): {ex.Message}");
            }
        }
    }
}
