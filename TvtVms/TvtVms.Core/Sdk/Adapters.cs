using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DevSdkByCS;
using TvtVms.Core.Sdk;

namespace TvtVms.Core.Sdk.Adapters
{
    // ────────────────────────────────────────────────────────────────
    //  TvtSdkClientAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkClientAdapter : ITvtSdkClient
    {
        public async Task<LoginResult> LoginAsync(string ip, int port, string user, string pass, CancellationToken ct = default)
        {
            return await Task.Run(() =>
            {
                var devInfo = new NET_SDK_DEVICEINFO();
                // Login returns UserID (session handle)
                int userId = DevSdkHelper.NET_SDK_Login(ip, (ushort)port, user, pass, ref devInfo);
                
                if (userId > 0)
                    return new LoginResult(true, userId, "OK");

                uint err = DevSdkHelper.NET_SDK_GetLastError();
                return new LoginResult(false, 0, $"SDK error 0x{err:X}");
            }, ct);
        }

        public async Task LogoutAsync(long sessionHandle)
        {
            await Task.Run(() => DevSdkHelper.NET_SDK_Logout((int)sessionHandle));
        }

        public async Task<bool> KeepAliveAsync(long sessionHandle)
        {
            // SDK keeps session alive via background threads. 
            // We can just call GetDeviceInfo to ensure it's still online.
            return await Task.Run(() =>
            {
                var devInfo = new NET_SDK_DEVICEINFO();
                return DevSdkHelper.NET_SDK_GetDeviceInfo((int)sessionHandle, ref devInfo);
            });
        }

        public long GetLastError() => DevSdkHelper.NET_SDK_GetLastError();
    }

    // ────────────────────────────────────────────────────────────────
    //  TvtSdkLiveAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkLiveAdapter : ITvtSdkLive
    {
        private readonly Dictionary<long, LIVE_DATA_CALLBACK> _cbHandles = new();

        public long StartLive(long sessionHandle, int channelId, StreamType type, IntPtr hwnd)
        {
            var clientInfo = new NET_SDK_CLIENTINFO
            {
                lChannel = channelId - 1, // 0-based
                streamType = type == StreamType.Main ? 0 : 1, // 0 = main, 1 = sub
                hPlayWnd = hwnd,
                bNoDecode = hwnd == IntPtr.Zero ? 1 : 0
            };

            // Start live play. We will set callback via RegisterLiveCallback.
            long liveHandle = DevSdkHelper.NET_SDK_LivePlay((int)sessionHandle, ref clientInfo, null, IntPtr.Zero);
            return liveHandle;
        }

        public void StopLive(long liveHandle)
        {
            if (liveHandle <= 0) return;
            DevSdkHelper.NET_SDK_StopLivePlay(liveHandle);
        }

        public void RegisterLiveCallback(long liveHandle, LiveDataCallback cb, IntPtr userData)
        {
            if (liveHandle <= 0) return;

            LIVE_DATA_CALLBACK nativeCb = (handle, frameInfo, pBuf, pUser) =>
            {
                try
                {
                    var buf = new byte[frameInfo.length];
                    Marshal.Copy(pBuf, buf, 0, (int)frameInfo.length);

                    bool isIFrame = frameInfo.keyFrame == 1;
                    var ft = frameInfo.frameType == 2 ? NalFrameType.Audio
                           : isIFrame                 ? NalFrameType.IFrame
                           :                            NalFrameType.Video;

                    var pkt = new NalPacket(buf, (int)frameInfo.length, ft,
                                            frameInfo.time / 1000, // micro to milli
                                            (int)frameInfo.channel + 1, CodecType.Unknown); // parser will enrich codec
                    cb(handle, pkt);
                }
                catch { }
            };

            _cbHandles[liveHandle] = nativeCb; // Keep reference to prevent GC
            DevSdkHelper.NET_SDK_SetLiveDataCallBack(liveHandle, nativeCb, userData);
        }

        public void UnregisterLiveCallback(long liveHandle)
        {
            DevSdkHelper.NET_SDK_SetLiveDataCallBack(liveHandle, null, IntPtr.Zero);
            _cbHandles.Remove(liveHandle);
        }

        public bool TryGetRtspUrl(long sessionHandle, int channelId, StreamType type, out string url)
        {
            url = string.Empty;
            return false;
        }
    }

    // ────────────────────────────────────────────────────────────────
    //  TvtSdkPlaybackAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkPlaybackAdapter : ITvtSdkPlayback
    {
        private readonly Dictionary<long, PLAY_DATA_CALLBACK> _cbHandles = new();

        public async Task<IReadOnlyList<RecordingSegment>> QueryRecordingsAsync(
            long sessionHandle, int channelId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await Task.Run(() =>
            {
                var results = new List<RecordingSegment>();
                int sdkCh   = channelId - 1;

                var st = DateTimeToDDTime(start);
                var et = DateTimeToDDTime(end);

                long findHandle = DevSdkHelper.NET_SDK_FindTime((int)sessionHandle, sdkCh, ref st, ref et);
                if (findHandle <= 0) return results;

                try
                {
                    var recTime = new NET_SDK_REC_TIME();
                    while (DevSdkHelper.NET_SDK_FindNextTime(findHandle, ref recTime) == 1) // 1 = Found
                        results.Add(new RecordingSegment(
                            DDTimeToDateTime(recTime.startTime),
                            DDTimeToDateTime(recTime.startTime).AddSeconds(1), // Fallback if stopTime isn't there
                            "continuous", 0));
                }
                finally
                {
                    DevSdkHelper.NET_SDK_FindTimeClose(findHandle);
                }

                return (IReadOnlyList<RecordingSegment>)results;
            }, ct);
        }

        public long StartPlayback(long sessionHandle, int channelId, DateTime start, DateTime end, IntPtr hwnd, bool mainStream = true)
        {
            int sdkCh = channelId - 1;
            uint[] channels = new uint[] { (uint)sdkCh };
            IntPtr[] hwnds = new IntPtr[] { hwnd };
            var st = DateTimeToDDTime(start);
            var et = DateTimeToDDTime(end);

            long pbHandle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(
                (int)sessionHandle, channels, 1, ref st, ref et, hwnds, mainStream);
            return pbHandle;
        }

        public void StopPlayback(long playbackHandle)
        {
            if (playbackHandle <= 0) return;
            DevSdkHelper.NET_SDK_StopPlayBack(playbackHandle);
            _cbHandles.Remove(playbackHandle);
        }

        public bool SeekPlayback(long playbackHandle, DateTime targetTime)
        {
            if (playbackHandle <= 0) return false;
            // PlayBackControl SEEK is SDK specific, usually dwControlCode=10 with unix timestamp
            long unixSec = new DateTimeOffset(targetTime).ToUnixTimeSeconds();
            return DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, 10, (int)unixSec, null);
        }

        public bool PausePlayback(long playbackHandle) => DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, 0, 0, null); // 0=Pause
        public bool ResumePlayback(long playbackHandle) => DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, 3, 0, null); // 3=Resume

        public void SetSpeed(long playbackHandle, float speed)
        {
            // SDK specific mapping. Assuming NET_SDK_RPB_SPEED mapping (1/32X to 32X)
            int code = speed >= 4.0f ? 8 : speed >= 2.0f ? 7 : speed <= 0.25f ? 4 : speed <= 0.5f ? 5 : 6;
            DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, 9, code, null); // 9=SetPos/Speed? (Verify TVT docs)
        }

        public void EnableAudio(long playbackHandle, bool enable)
        {
            int cmd = enable ? 7 : 8; // StartAudio=7, StopAudio=8
            DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, cmd, 0, null);
        }

        public void RegisterPlaybackCallback(long playbackHandle, PlaybackDataCb dataCb, PlaybackProgressCb progressCb, IntPtr userData)
        {
            if (playbackHandle <= 0) return;

            PLAY_DATA_CALLBACK nativeCb = (handle, frameInfo, pBuf, pUser) =>
            {
                try
                {
                    var buf = new byte[frameInfo.length];
                    Marshal.Copy(pBuf, buf, 0, (int)frameInfo.length);

                    bool isIFrame = frameInfo.keyFrame == 1;
                    var ft = frameInfo.frameType == 2 ? NalFrameType.Audio
                           : isIFrame                 ? NalFrameType.IFrame
                           :                            NalFrameType.Video;

                    dataCb(handle, new NalPacket(buf, (int)frameInfo.length, ft,
                                                 frameInfo.time / 1000,
                                                 (int)frameInfo.channel + 1, CodecType.Unknown));
                }
                catch { }
            };

            _cbHandles[playbackHandle] = nativeCb;
            DevSdkHelper.NET_SDK_SetPlayDataCallBack(playbackHandle, nativeCb, userData);
        }

        // ── Time Helpers ──────────────

        private static DD_TIME DateTimeToDDTime(DateTime dt) => new DD_TIME
        {
            year = (ushort)dt.Year, month = (byte)dt.Month, mday = (byte)dt.Day,
            hour = (byte)dt.Hour, minute = (byte)dt.Minute, second = (byte)dt.Second
        };

        private static DateTime DDTimeToDateTime(DD_TIME dt)
        {
            try { return new DateTime(dt.year, dt.month, dt.mday, dt.hour, dt.minute, dt.second); }
            catch { return DateTime.MinValue; }
        }
    }

    // ────────────────────────────────────────────────────────────────
    //  TvtSdkEventsAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkEventsAdapter : ITvtSdkEvents
    {
        private NET_MESSAGE_CALLBACK? _msgCb;

        public void SubscribeAlarms(long sessionHandle, AlarmEventCallback cb)
        {
            _msgCb = (cmd, userId, pBuf, len, pUser) =>
            {
                if (cmd == 1) // usually 1 == ALARM
                {
                    var ai = Marshal.PtrToStructure<NET_SDK_ALARMINFO>(pBuf);
                    var type = ai.dwAlarmType == 1 ? AlarmType.Motion : AlarmType.Other; // 1 = Motion
                    cb(new AlarmEvent((int)ai.dwChannel + 1, type, DateTime.Now, "SN"));
                }
            };
            DevSdkHelper.NET_SDK_SetDVRMessageCallBack(_msgCb, IntPtr.Zero);
            DevSdkHelper.NET_SDK_SetupAlarmChan((int)sessionHandle);
        }

        public void UnsubscribeAlarms(long sessionHandle)
        {
            DevSdkHelper.NET_SDK_SetDVRMessageCallBack(null, IntPtr.Zero);
            _msgCb = null;
        }

        public Task<IReadOnlyList<AlarmEvent>> PollAlarmsAsync(long s, DateTime d, CancellationToken c)
            => Task.FromResult<IReadOnlyList<AlarmEvent>>([]);
    }

    // ────────────────────────────────────────────────────────────────
    //  TvtSdkTalkAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkTalkAdapter : ITvtSdkTalk
    {
        public long StartTalk(long sessionHandle, int channelId = 0)
        {
            return DevSdkHelper.NET_SDK_StartVoiceCom((int)sessionHandle, false, null, IntPtr.Zero, channelId - 1);
        }

        public void StopTalk(long talkHandle)
        {
            if (talkHandle > 0) DevSdkHelper.NET_SDK_StopVoiceCom(talkHandle);
        }

        public bool SendTalkData(long talkHandle, byte[] encoded, int length)
        {
            if (talkHandle <= 0) return false;
            
            // Pin the byte array and pass the pointer
            GCHandle handle = GCHandle.Alloc(encoded, GCHandleType.Pinned);
            try
            {
                return DevSdkHelper.NET_SDK_VoiceComSendData(talkHandle, handle.AddrOfPinnedObject(), length);
            }
            finally
            {
                handle.Free();
            }
        }

        public TalkFmt GetPreferredFormat(long talkHandle) => TalkFmt.G711A;
    }

    // ────────────────────────────────────────────────────────────────
    //  TvtSdkDiscoveryAdapter
    // ────────────────────────────────────────────────────────────────

    public sealed class TvtSdkDiscoveryAdapter : ITvtSdkDiscovery
    {
        private uint _searchHandle;
        private IPTool_SearchDataCallBackEx? _searchCb;

        public void StartSearch(Action<DiscoveredDevice> onDeviceFound)
        {
            StopSearch();

            _searchCb = new IPTool_SearchDataCallBackEx((IntPtr hwaddr, IntPtr szDevIP, int opt, ref SEARCHED_DEVICE_INFO pData, IntPtr pParam, string szRecvFromNIC) =>
            {
                try
                {
                    string ip = Marshal.PtrToStringAnsi(szDevIP) ?? "";
                    string name = System.Text.Encoding.UTF8.GetString(pData.devName).TrimEnd('\0');
                    string type = System.Text.Encoding.UTF8.GetString(pData.deviceType).TrimEnd('\0');
                    string model = System.Text.Encoding.UTF8.GetString(pData.szproductModel).TrimEnd('\0');
                    string version = System.Text.Encoding.UTF8.GetString(pData.szVersion).TrimEnd('\0');
                    
                    byte[] macBytes = new byte[6];
                    Marshal.Copy(hwaddr, macBytes, 0, 6);
                    string mac = BitConverter.ToString(macBytes).Replace("-", ":");

                    var device = new DiscoveredDevice(
                        ip, pData.netport, mac, name, 
                        type, model, version, pData.nChannelCount);
                    
                    onDeviceFound?.Invoke(device);
                }
                catch { }
            });

            // Use null for the first callback if it causes issues, assuming the managed wrapper allows it
            _searchHandle = DevSdkHelper.NET_SDK_DiscoverDeviceStart(null!, _searchCb, IntPtr.Zero, 0xFFFFFFFF, 100);
        }

        public void StopSearch()
        {
            if (_searchHandle != 0)
            {
                DevSdkHelper.NET_SDK_DiscoverDeviceStop(_searchHandle);
                _searchHandle = 0;
            }
            _searchCb = null;
        }
    }
}
