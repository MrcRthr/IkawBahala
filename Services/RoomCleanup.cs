using IkawBahala.Data;
using IkawBahala.Hubs;
using IkawBahala.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Services;

// ROOM CLEANUP
// pag 5 minutes na yung room sa lobby tapos host pa lang yung nandoon (walang nag-join), buburahin na
public class RoomCleanup
{
    public static readonly TimeSpan LobbyTimeout = TimeSpan.FromMinutes(5);

    private readonly ApplicationDbContext _db;
    public RoomCleanup(ApplicationDbContext db) => _db = db;

    // ibinabalik yung mga code ng binurang room (para masabihan yung host)
    public async Task<List<string>> RemoveExpiredAsync(DateTime nowUtc)
    {
        var cutoff = nowUtc - LobbyTimeout;
        var expired = await _db.Rooms
            .Include(r => r.Members)
            .Where(r => r.Status == RoomStatus.Lobby && r.CreatedAt <= cutoff && r.Members.Count <= 1)
            .ToListAsync();
        if (expired.Count == 0) return [];

        _db.Rooms.RemoveRange(expired);
        await _db.SaveChangesAsync();
        return expired.Select(r => r.Code).ToList();
    }
}

// tumatakbo sa background habang naka-on yung app, every 30 seconds
public class RoomCleanupWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly IHubContext<RoomHub> _hub;
    private readonly ILogger<RoomCleanupWorker> _log;

    public RoomCleanupWorker(IServiceScopeFactory scopes, IHubContext<RoomHub> hub, ILogger<RoomCleanupWorker> log)
    {
        _scopes = scopes;
        _hub = hub;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (await timer.WaitForNextTickAsync(stop))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var codes = await scope.ServiceProvider.GetRequiredService<RoomCleanup>().RemoveExpiredAsync(DateTime.UtcNow);
                foreach (var code in codes)
                    await _hub.Clients.Group(code).SendAsync("RoomExpired", stop);
                if (codes.Count > 0) _log.LogInformation("Closed {Count} empty room(s): {Codes}", codes.Count, string.Join(", ", codes));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // hal. naka-off saglit yung database, subukan ulit sa susunod
                _log.LogWarning(ex, "Room cleanup failed, will try again");
            }
        }
    }
}
