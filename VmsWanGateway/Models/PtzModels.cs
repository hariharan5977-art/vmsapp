namespace VmsWanGateway.Models;

public record PtzRequest(string DeviceId, int ChannelId, string Command, int Speed, string Action);
public record PresetRequest(string DeviceId, int ChannelId, int PresetId);
