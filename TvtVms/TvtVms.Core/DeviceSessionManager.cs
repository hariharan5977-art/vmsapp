using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TvtVms.Core.Sdk;
using TvtVms.Core.Utilities;

namespace TvtVms.Core
{
    // ─────────────────────────────────────────────────
    //  DeviceSessionManager
    // ─────────────────────────────────────────────────

    public enum SessionState { Disconnected, Connecting, Connected, Reconnecting, Error }

    public record DeviceConfig(string Id, string Ip, int Port, string Username, string Password);

    public sealed class DeviceSession
    {
        public string DeviceId  { get; init; } = "";
        public long   Handle    { get; set; }
        public SessionState State { get; set; } = SessionState.Disconnected;
        public DateTime LastKeepalive { get; set; }
        public DeviceConfig Config { get; init; } = null!;
    }

    public sealed class DeviceSessionManager : IAsyncDisposable
    {
        private readonly ITvtSdkClient _sdk;
        private readonly Dictionary<string, DeviceSession> _sessions = new();
        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly CancellationTokenSource _cts = new();

        public event Action<string, SessionState>? SessionStateChanged;

        public DeviceSessionManager(ITvtSdkClient sdk)
        {
            _sdk = sdk;
            _ = Task.Run(KeepAliveLoopAsync);
        }

        public async Task<DeviceSession> GetOrLoginAsync(DeviceConfig cfg, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try
            {
                if (_sessions.TryGetValue(cfg.Id, out var ex) && ex.State == SessionState.Connected)
                    return ex;

                var s = new DeviceSession { DeviceId = cfg.Id, Config = cfg, State = SessionState.Connecting };
                _sessions[cfg.Id] = s;
                SessionStateChanged?.Invoke(cfg.Id, SessionState.Connecting);

                var res = await RetryPolicy.ExecuteAsync(
                    async c => await _sdk.LoginAsync(cfg.Ip, cfg.Port, cfg.Username, cfg.Password, c),
                    maxRetries: 3, ct: ct);

                if (!res.Success) throw new Exception($"Login failed: {res.Message}");

                s.Handle = res.Handle;
                s.State  = SessionState.Connected;
                s.LastKeepalive = DateTime.UtcNow;
                SessionStateChanged?.Invoke(cfg.Id, SessionState.Connected);
                return s;
            }
            finally { _lock.Release(); }
        }

        public DeviceSession? GetSession(string deviceId) =>
            _sessions.TryGetValue(deviceId, out var s) ? s : null;

        public async Task DisconnectAsync(string deviceId)
        {
            await _lock.WaitAsync();
            try
            {
                if (_sessions.TryGetValue(deviceId, out var s))
                {
                    await _sdk.LogoutAsync(s.Handle);
                    s.State = SessionState.Disconnected;
                    _sessions.Remove(deviceId);
                    SessionStateChanged?.Invoke(deviceId, SessionState.Disconnected);
                }
            }
            finally { _lock.Release(); }
        }

        private async Task KeepAliveLoopAsync()
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));
            while (await timer.WaitForNextTickAsync(_cts.Token))
            {
                List<DeviceSession> list;
                await _lock.WaitAsync(_cts.Token);
                try { list = [.. _sessions.Values.Where(s => s.State == SessionState.Connected)]; }
                finally { _lock.Release(); }

                foreach (var s in list)
                {
                    try
                    {
                        if (!await _sdk.KeepAliveAsync(s.Handle)) await ReconnectAsync(s);
                        else s.LastKeepalive = DateTime.UtcNow;
                    }
                    catch { await ReconnectAsync(s); }
                }
            }
        }

        private Task ReconnectAsync(DeviceSession s) => Task.Run(async () =>
        {
            s.State = SessionState.Reconnecting;
            SessionStateChanged?.Invoke(s.DeviceId, SessionState.Reconnecting);
            try
            {
                var res = await RetryPolicy.ExecuteAsync(
                    async ct => await _sdk.LoginAsync(s.Config.Ip, s.Config.Port,
                                                      s.Config.Username, s.Config.Password, ct),
                    maxRetries: 10, maxDelay: TimeSpan.FromSeconds(60), ct: _cts.Token);
                s.Handle = res.Handle;
                s.State  = SessionState.Connected;
                SessionStateChanged?.Invoke(s.DeviceId, SessionState.Connected);
            }
            catch { s.State = SessionState.Error; }
        });

        public async ValueTask DisposeAsync()
        {
            _cts.Cancel();
            foreach (var s in _sessions.Values) await _sdk.LogoutAsync(s.Handle);
        }
    }
}
