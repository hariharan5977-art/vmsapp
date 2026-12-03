namespace VmsWanGateway.Models;

public record StartLiveRequest(string DeviceId, int ChannelId, int StreamType = 0, bool PreferRaw = true);
public record LiveStreamStartResponse(string SessionId, string WsUrl, object[] IceServers);
public record LiveStreamStopResponse(bool Stopped, string SessionId);
public record LiveStreamPrewarmResponse(bool Queued, string DeviceId);
public record StreamDiagnosticsResponse(
    string SessionId,
    string DeviceId,
    string Type,
    string BridgeState,
    long BytesTransferred,
    double UptimeSeconds,
    double TimeSinceFirstFrame,
    bool HasRemoteWebSocket
);
