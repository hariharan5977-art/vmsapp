namespace Vms.Core.Models;

public class BridgeDeviceStatusDto 
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public uint SdkSessionId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Channels { get; set; }
    public string Status { get; set; } = string.Empty;
}
