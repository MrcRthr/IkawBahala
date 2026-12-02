using IkawBahala.Data;
using IkawBahala.Models;

namespace IkawBahala.Services;

// TASK: filter the places, drop the ones that are too far, then shuffle them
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
        throw new NotImplementedException("not built yet, see the TODO above");
    }

    // SHUFFLE
    // same seed = same order, so everyone in a room gets the same deck
    public static void Shuffle<T>(List<T> list, int seed)
    {
        // TODO
        // fisher-yates shuffle using new Random(seed)
        throw new NotImplementedException("not built yet, see the TODO above");
    }

    // DISTANCE
    // haversine formula, gives the straight-line distance in km between two points
    public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        // TODO
        // a = sin²(dLat/2) + cos(lat1) · cos(lat2) · sin²(dLng/2)
        // distance = 6371 · 2 · atan2(√a, √(1 − a))   (angles in radians, 6371 = earth radius in km)
        throw new NotImplementedException("not built yet, see the TODO above");
    }
}
