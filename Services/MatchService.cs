using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Services;

// MATCH SERVICE
// sine-save yung mga vote tapos dine-decide yung result ng room (match, tie o no match)
// RULES
// pag pare-pareho ni-like ng lahat yung isang place = match agad
// pag tapos na lahat: isang top place = match, may tie = tie (host bahala), walang like = no match
public class MatchService : IMatchService
{
    private readonly ApplicationDbContext _db;
    public MatchService(ApplicationDbContext db) => _db = db;

    // RECORD SWIPE
    // sine-save yung isang swipe para sa current round
    // ibabalik yung venue id kung dahil sa swipe na 'to nagkasundo lahat, kung hindi null
    public async Task<int?> RecordSwipeAsync(Room room, string userId, int venueId, bool liked)
    {
        // tapos na yung botohan (hal. may nag-match na), wala nang sine-save
        if (room.Status != RoomStatus.Swiping) return room.MatchedVenueId;

        // isang beses lang per place per round, kahit ma-double tap
        bool exists = await _db.Swipes.AnyAsync(s => s.RoomId == room.Id && s.Round == room.Round
                                                  && s.UserId == userId && s.VenueId == venueId);
        if (!exists)
        {
            var swipe = new Swipe { RoomId = room.Id, Round = room.Round, UserId = userId, VenueId = venueId, Liked = liked };
            _db.Swipes.Add(swipe);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // sabay na dumating yung parehong swipe, yung unique index na ang humarang
                // ok lang, naka-save na yung isa
                _db.Entry(swipe).State = EntityState.Detached;
            }
        }
        if (!liked) return null;

        // UNANIMOUS MATCH
        // lahat ng nag-join ni-like 'to ngayong round
        int members = await _db.RoomMembers.CountAsync(m => m.RoomId == room.Id);
        int likes = await _db.Swipes.CountAsync(s => s.RoomId == room.Id && s.Round == room.Round
                                                 && s.VenueId == venueId && s.Liked);
        if (likes < members) return null;

        room.Status = RoomStatus.Matched;
        room.MatchedVenueId = venueId;
        await _db.SaveChangesAsync();
        return venueId;
    }

    // FINISH
    // mina-mark na tapos na yung tao sa deck
    // pag tapos na lahat, i-decide kung Matched, Tie o NoMatch
    public async Task FinishAsync(Room room, string userId)
    {
        var member = await _db.RoomMembers.FirstOrDefaultAsync(m => m.RoomId == room.Id && m.UserId == userId);
        if (member == null) return;
        member.Finished = true;
        await _db.SaveChangesAsync();

        if (room.Status != RoomStatus.Swiping) return;
        bool allDone = await _db.RoomMembers.Where(m => m.RoomId == room.Id).AllAsync(m => m.Finished);
        if (!allDone) return;

        var top = await GetTiedVenueIdsAsync(room.Id, room.Round);
        if (top.Count == 0)
        {
            // walang ni-like kahit isa (round 1 lang 'to nangyayari, sa revote yung dating tie pa rin)
            room.Status = RoomStatus.NoMatch;
        }
        else if (top.Count == 1)
        {
            room.Status = RoomStatus.Matched;
            room.MatchedVenueId = top[0];
        }
        else
        {
            room.Status = RoomStatus.Tie;
        }
        await _db.SaveChangesAsync();
    }

    // TIED VENUES
    // yung mga place id na pinakamaraming like ngayong round
    // kung walang nag-like sa revote, yung tie nung nakaraang round pa rin
    public async Task<List<int>> GetTiedVenueIdsAsync(int roomId, int round)
    {
        for (int r = round; r >= 1; r--)
        {
            var tally = await _db.Swipes
                .Where(s => s.RoomId == roomId && s.Round == r && s.Liked)
                .GroupBy(s => s.VenueId)
                .Select(g => new { VenueId = g.Key, Likes = g.Count() })
                .ToListAsync();
            if (tally.Count == 0) continue;

            int top = tally.Max(t => t.Likes);
            return tally.Where(t => t.Likes == top).Select(t => t.VenueId).OrderBy(id => id).ToList();
        }
        return [];
    }
}
