using VmsWanGateway.Auth;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Background;

/// <summary>
/// Cleans up expired refresh tokens and stale relay sessions.
/// Runs every 60 seconds.
/// </summary>
public class SessionCleanupWorker : BackgroundService
{
    private readonly RelaySessionStore _relayStore;
    private readonly ILogger<SessionCleanupWorker> _logger;
    private static readonly TimeSpan StaleRelayTimeout = TimeSpan.FromMinutes(2);

    public SessionCleanupWorker(RelaySessionStore relayStore, ILogger<SessionCleanupWorker> logger)
    {
        _relayStore = relayStore;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[SessionCleanup] Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);

            // Clean up expired JWT refresh tokens
            RefreshTokenStore.Cleanup();
            _logger.LogDebug("[SessionCleanup] Refresh token cleanup complete.");

            // Clean up stale relay sessions (no activity for 2 mins)
            var stale = _relayStore.GetStale(StaleRelayTimeout).ToList();
            foreach (var session in stale)
            {
                _logger.LogInformation("[SessionCleanup] Removing stale relay session {sid} (last activity: {la})",
                    session.SessionId, session.LastActivity);
                await _relayStore.RemoveAsync(session.SessionId);
            }

            if (stale.Count > 0)
                _logger.LogInformation("[SessionCleanup] Removed {n} stale relay sessions.", stale.Count);
        }

        _logger.LogInformation("[SessionCleanup] Worker stopped.");
    }
}
