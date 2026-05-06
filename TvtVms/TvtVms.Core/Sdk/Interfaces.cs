using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// ─────────────────────────────────────────────────────
//  SDK ADAPTER LAYER  —  map these to DevSdkByCS.dll
// ─────────────────────────────────────────────────────

namespace TvtVms.Core.Sdk
{
    // ── Shared types ──────────────────────────────────

    public enum StreamType  { Main = 0, Sub = 1 }
    public enum NalFrameType{ Unknown = 0, Video = 1, Audio = 2, IFrame = 3 }
    public enum PlaybackState{ Playing, Paused, Ended, Error }
    public enum AlarmType   { Motion, VideoLoss, InputAlarm, Tamper, Other }
    public enum TalkFmt     { G711A, G711U, PCM16k, PCM8k }
    public enum SessionState { Offline, Connecting, Connected, Reconnecting, Error }

    public record LoginResult(bool Success, long Handle, string Message);

    public record NalPacket(
        byte[] Data, int Length, NalFrameType FrameType,
        long TimestampMs, int Channel, CodecType Codec);

    public enum CodecType { Unknown, H264, H265 }

    public record RecordingSegment(
        DateTime Start, DateTime End, string Type, long FileSizeBytes);

    public record AlarmEvent(
        int Channel, AlarmType Type, DateTime Timestamp, string DeviceId);

    // ── Delegates ────────────────────────────────────

    public delegate void LiveDataCallback    (long handle, NalPacket pkt);
    public delegate void PlaybackDataCb      (long handle, NalPacket pkt);
    public delegate void PlaybackProgressCb  (long handle, DateTime time, PlaybackState state);
    public delegate void AlarmEventCallback  (AlarmEvent evt);

    // ── ITvtSdkClient ────────────────────────────────

    /// <summary>Session login / logout / keepalive. Map to NET_SDK_Login / Logout / KeepAlive.</summary>
    public interface ITvtSdkClient
    {
        Task<LoginResult> LoginAsync(string ip, int port, string user, string pass,
                                     CancellationToken ct = default);
        Task LogoutAsync(long sessionHandle);
        Task<bool> KeepAliveAsync(long sessionHandle);
        long GetLastError();
    }

    // ── ITvtSdkLive ──────────────────────────────────

    /// <summary>Live stream control. Map to NET_SDK_RealPlay_V2 / NET_SDK_StopRealPlay.</summary>
    public interface ITvtSdkLive
    {
        /// <summary>Start live; hwnd=IntPtr.Zero for callback-only mode (no window).</summary>
        long StartLive(long sessionHandle, int channelId, StreamType type, IntPtr hwnd);
        void StopLive(long liveHandle);
        void RegisterLiveCallback(long liveHandle, LiveDataCallback cb, IntPtr userData);
        void UnregisterLiveCallback(long liveHandle);
        bool TryGetRtspUrl(long sessionHandle, int channelId, StreamType type, out string url);
    }

    // ── ITvtSdkPlayback ──────────────────────────────

    /// <summary>Recording query + playback control. Map to NET_SDK_PlayBackByTimeEx etc.</summary>
    public interface ITvtSdkPlayback
    {
        Task<IReadOnlyList<RecordingSegment>> QueryRecordingsAsync(
            long sessionHandle, int channelId,
            DateTime start, DateTime end, CancellationToken ct = default);

        long StartPlayback(long sessionHandle, int channelId,
                           DateTime start, DateTime end, IntPtr hwnd, bool mainStream = true);
        void StopPlayback   (long playbackHandle);
        bool SeekPlayback   (long playbackHandle, DateTime targetTime);
        bool PausePlayback  (long playbackHandle);
        bool ResumePlayback (long playbackHandle);
        void SetSpeed       (long playbackHandle, float speed);
        void EnableAudio    (long playbackHandle, bool enable);

        void RegisterPlaybackCallback(long playbackHandle,
                                      PlaybackDataCb dataCb,
                                      PlaybackProgressCb progressCb,
                                      IntPtr userData);
    }

    // ── ITvtSdkEvents ────────────────────────────────

    /// <summary>Alarm / motion events. Map to NET_SDK_SetAlarmCallBack or poll equivalent.</summary>
    public interface ITvtSdkEvents
    {
        void SubscribeAlarms  (long sessionHandle, AlarmEventCallback cb);
        void UnsubscribeAlarms(long sessionHandle);
        /// <summary>Fallback poll — use when push events are unavailable.</summary>
        Task<IReadOnlyList<AlarmEvent>> PollAlarmsAsync(
            long sessionHandle, DateTime since, CancellationToken ct);
    }

    // ── ITvtSdkTalk ──────────────────────────────────

    /// <summary>Two-way audio. Map to NET_SDK_StartTalk / NET_SDK_StopTalk / NET_SDK_TalkSendData.</summary>
    public interface ITvtSdkTalk
    {
        long StartTalk (long sessionHandle, int channelId = 0);
        void StopTalk  (long talkHandle);
        bool SendTalkData(long talkHandle, byte[] encoded, int length);
        TalkFmt GetPreferredFormat(long talkHandle);
    }

    // ── ITvtSdkDiscovery ──────────────────────────────

    public record DiscoveredDevice(
        string IP, int Port, string Mac, string Name,
        string Type, string Model, string Version, int ChannelCount);

    /// <summary>LAN search functionality. Map to NET_SDK_DiscoverDeviceStart / Stop.</summary>
    public interface ITvtSdkDiscovery
    {
        void StartSearch(Action<DiscoveredDevice> onDeviceFound);
        void StopSearch();
    }
}
