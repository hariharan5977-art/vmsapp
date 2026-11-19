using System.Collections.Concurrent;

namespace VmsWanGateway.Auth;

/// <summary>
/// In-memory refresh token store.
/// For multi-instance production: replace with Redis or a DB-backed store.
/// </summary>
public static class RefreshTokenStore
{
    private static readonly ConcurrentDictionary<string, (string UserId, DateTime Expires)> _tokens = new();

    public static void Store(string token, string userId, int days)
        => _tokens[token] = (userId, DateTime.UtcNow.AddDays(days));

    public static (bool Valid, string UserId) Validate(string token)
    {
        if (_tokens.TryGetValue(token, out var t) && t.Expires > DateTime.UtcNow)
            return (true, t.UserId);
        return (false, "");
    }

    public static void Revoke(string token) => _tokens.TryRemove(token, out _);

    public static void Cleanup()
    {
        var expired = _tokens.Where(kv => kv.Value.Expires < DateTime.UtcNow)
                              .Select(kv => kv.Key).ToList();
        expired.ForEach(k => _tokens.TryRemove(k, out _));
    }
}
