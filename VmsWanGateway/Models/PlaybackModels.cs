namespace VmsWanGateway.Models;

public record PlaybackSearchRequest(string DeviceId, int ChannelId, DateTime StartTime, DateTime EndTime);
public record PlaybackStartRequest(string DeviceId, int ChannelId, DateTime StartTime, DateTime EndTime, int Speed = 1);
public record PlaybackControlRequest(string SessionId, string Action, long? SeekPosition);
public record PlaybackStartResponse(string SessionId, string WsUrl);
public record PlaybackStopResponse(bool Stopped, string SessionId);
