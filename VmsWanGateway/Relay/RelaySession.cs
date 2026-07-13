using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Threading;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Relay;

public enum RelayType { Live, Playback }

/// <summary>
/// Represents one active remote media relay session.
/// Holds the CancellationToken that controls the relay loop lifetime.
/// </summary>
public sealed class RelaySession : IAsyncDisposable
{
    public string SessionId { get; } = Guid.NewGuid().ToString("N");
    public string UserId { get; init; } = "";
    public string DeviceId { get; init; } = "";
    public int ChannelId { get; init; }
    public int StreamType { get; init; }
    public RelayType Type { get; init; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    public DateTime LastActivity { get; private set; } = DateTime.UtcNow;
    public CancellationTokenSource Cts { get; } = new();
    public string? BridgeSessionId { get; set; }

    // Diagnostics
    public string BridgeState { get; set; } = "Initializing";
    public DateTime? FirstFrameReceivedAt { get; set; }
    private long _bytesTransferred;
    public long BytesTransferred => Interlocked.Read(ref _bytesTransferred);
    public void AddBytesTransferred(long bytes) => Interlocked.Add(ref _bytesTransferred, bytes);

    // Attached remote WebSocket (fallback when WebRTC not used)
    public WebSocket? RemoteWebSocket { get; set; }

    private int _isSending = 0;
    public bool TryStartSend() => System.Threading.Interlocked.CompareExchange(ref _isSending, 1, 0) == 0;
    public void EndSend() => System.Threading.Interlocked.Exchange(ref _isSending, 0);

    public void Touch() => LastActivity = DateTime.UtcNow;
    public bool IsStale(TimeSpan timeout) => DateTime.UtcNow - LastActivity > timeout;

    public async ValueTask DisposeAsync()
    {
        try { Cts.Cancel(); } catch { }
        try { Cts.Dispose(); } catch { }
        if (RemoteWebSocket?.State == WebSocketState.Open)
        {
            try
            {
                await RemoteWebSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure, "Relay ended", CancellationToken.None);
            }
            catch { }
        }
    }
}

/// <summary>
/// Thread-safe store for all active relay sessions.
/// </summary>
public class RelaySessionStore
{
    private readonly ConcurrentDictionary<string, RelaySession> _sessions = new();

    public RelaySession Create(string userId, string deviceId, int channelId, int streamType, RelayType type)
    {
        var session = new RelaySession
        {
            UserId = userId,
            DeviceId = deviceId,
            ChannelId = channelId,
            StreamType = streamType,
            Type = type
        };
        _sessions[session.SessionId] = session;
        return session;
    }

    public RelaySession? Get(string sessionId)
        => _sessions.TryGetValue(sessionId, out var s) ? s : null;

    public IEnumerable<RelaySession> GetAll() => _sessions.Values;

    public IEnumerable<RelaySession> GetStale(TimeSpan timeout)
        => _sessions.Values.Where(s => s.IsStale(timeout));

    public async Task RemoveAsync(string sessionId)
    {
        if (_sessions.TryRemove(sessionId, out var s))
            await s.DisposeAsync();
    }

    public async Task RemoveAllForUserAsync(string userId)
    {
        var userSessions = _sessions.Values.Where(s => s.UserId == userId).ToList();
        foreach (var s in userSessions)
            await RemoveAsync(s.SessionId);
    }
}
