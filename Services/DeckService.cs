using IkawBahala.Data;
using IkawBahala.Models;

namespace IkawBahala.Services;

// OWNER: member 2 (step 5.2, fixes 17.2)
// turns the filters into a shuffled list of places (the "deck")
// solo mode and rooms both use this
public class DeckService
{
    private readonly ApplicationDbContext _db;
    public DeckService(ApplicationDbContext db) => _db = db;

    // GET DECK
    public async Task<List<Venue>> GetDeckAsync(FilterViewModel f, int seed)
    {
        // TODO
        // 1. filter by MaxPriceTier and Category with linq on _db.Venues, then ToListAsync()
        // 2. keep only the ones within f.RadiusKm using DistanceKm(...)
        // 3. Shuffle(venues, seed) and return it
        await Task.CompletedTask;
        throw new NotImplementedException("step 5.2");
    }

    // SHUFFLE
    // same seed = same order, so everyone in a room gets the same deck
    public static void Shuffle<T>(List<T> list, int seed)
    {
        // TODO
        // fisher-yates shuffle using new Random(seed)
        throw new NotImplementedException("fixes 17.2");
    }

    // DISTANCE
    // haversine formula, gives the straight-line distance in km between two points
    public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        // TODO
        // formula is in step 5.2
        throw new NotImplementedException("step 5.2");
    }
}
