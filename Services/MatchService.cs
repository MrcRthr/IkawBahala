using IkawBahala.Data;
using IkawBahala.Models;

namespace IkawBahala.Services;

// TASK: i-save yung mga vote tapos i-decide yung result ng room (match, tie o no match)
// RULES
// pag pare-pareho ni-like ng lahat yung isang place = match agad
// pag tapos na lahat: isang top place = match, may tie = tie (host bahala), walang like = no match
public class MatchService
{
    private readonly ApplicationDbContext _db;
    public MatchService(ApplicationDbContext db) => _db = db;

    // RECORD SWIPE
    // sine-save yung isang swipe para sa current round
    // ibabalik yung venue id kung dahil sa swipe na 'to nagkasundo lahat, kung hindi null
    public async Task<int?> RecordSwipeAsync(Room room, string userId, int venueId, bool liked)
    {
        // TODO
        // i-save yung swipe isang beses lang (kasama room.Round)
        // kung like 'to tapos likes == dami ng members, gawing Matched tapos save
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // FINISH
    // mina-mark na tapos na yung tao sa deck
    // pag tapos na lahat, i-decide kung Matched, Tie o NoMatch
    public async Task FinishAsync(Room room, string userId)
    {
        // TODO
        // gawing Finished = true, tapos kung tapos na lahat ng members, gamitin GetTiedVenueIdsAsync para sa status
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // TIED VENUES
    // yung mga place id na pinakamaraming like ngayong round
    // kung walang nag-like sa revote, yung tie nung nakaraang round pa rin
    public async Task<List<int>> GetTiedVenueIdsAsync(int roomId, int round)
    {
        // TODO
        // i-group yung liked swipes by VenueId, kunin yung top count, balik sa previous rounds kung wala
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }
}
