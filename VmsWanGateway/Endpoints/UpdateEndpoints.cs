using Microsoft.AspNetCore.Mvc;

namespace VmsWanGateway.Endpoints;

public static class UpdateEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/system");

        // GET /wan/system/update-check
        group.MapGet("/update-check", () => Results.Json(new
        {
            success = true,
            version = "1.4.5",
            releaseNotes = "System update v1.4.5: High-contrast Eye icon vector rendering & Login screen Confirm Password registration.",
            downloadUrl = "/wan/system/download-update"
        }));
    }
}
