using IkawBahala.Data;
using IkawBahala.Models;

namespace IkawBahala.Services;

// TASK: save the votes and decide each room's result (match, tie or no match)
// RULES
// everyone likes the same place = instant match
// once everyone's done: one top place = match, a few tied = tie (host decides), zero likes = no match
public class MatchService
{
    private readonly ApplicationDbContext _db;
    public MatchService(ApplicationDbContext db) => _db = db;

    // RECORD SWIPE
    // saves one swipe for the current round
    // gives back the venue id if this swipe made everyone agree, otherwise null
    public async Task<int?> RecordSwipeAsync(Room room, string userId, int venueId, bool liked)
    {
        // TODO
        // save the swipe once (with room.Round)
        // if it's a like and likes == number of members, set Matched and save
        await Task.CompletedTask;
        throw new NotImplementedException("not built yet, see the TODO above");
    }

    // FINISH
    // marks someone as done with the deck
    // when everyone's done, decide: Matched, Tie or NoMatch
    public async Task FinishAsync(Room room, string userId)
    {
        // TODO
        // set Finished = true, and if all members are finished use GetTiedVenueIdsAsync to pick the status
        await Task.CompletedTask;
        throw new NotImplementedException("not built yet, see the TODO above");
    }

    // TIED VENUES
    // the place ids with the most likes this round
    // if nobody liked anything in a revote, the last round's tie stays
    public async Task<List<int>> GetTiedVenueIdsAsync(int roomId, int round)
    {
        // TODO
        // group the liked swipes by VenueId, keep the top count, fall back to earlier rounds if empty
        await Task.CompletedTask;
        throw new NotImplementedException("not built yet, see the TODO above");
    }
}
