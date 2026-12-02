using IkawBahala.Data;
using IkawBahala.Models;

namespace IkawBahala.Services;

// TASK: i-filter yung mga place, tanggalin yung masyadong malayo, tapos i-shuffle
// ginagawa nitong shuffled list ng mga place (yung "deck") base sa filters
// gamit 'to ng solo mode tsaka ng rooms
public class DeckService
{
    private readonly ApplicationDbContext _db;
    public DeckService(ApplicationDbContext db) => _db = db;

    // GET DECK
    public async Task<List<Venue>> GetDeckAsync(FilterViewModel f, int seed)
    {
        // TODO
        // 1. i-filter by MaxPriceTier tsaka Category gamit linq sa _db.Venues, tapos ToListAsync()
        // 2. yung pasok lang sa f.RadiusKm ang itira, gamit DistanceKm(...)
        // 3. Shuffle(venues, seed) tapos i-return
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // SHUFFLE
    // parehong seed = parehong order, kaya iisa yung deck ng lahat sa isang room
    public static void Shuffle<T>(List<T> list, int seed)
    {
        // TODO
        // fisher-yates shuffle gamit new Random(seed)
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // DISTANCE
    // haversine formula, binibigay yung straight-line na layo (km) ng dalawang point
    public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        // TODO
        // a = sin²(dLat/2) + cos(lat1) · cos(lat2) · sin²(dLng/2)
        // distance = 6371 · 2 · atan2(√a, √(1 − a))   (radians dapat yung angles, 6371 = radius ng earth in km)
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }
}
