namespace VmsWanGateway.Models;

public record UpdateCheckResponse(bool Success, string Version, string ReleaseNotes, string DownloadUrl);
public record HealthResponse(string Status, string Service, DateTime Timestamp);
