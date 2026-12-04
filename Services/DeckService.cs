using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Services;

// DECK SERVICE
// ginagawa nitong shuffled list ng mga place (yung "deck") base sa filters
// gamit 'to ng solo mode tsaka ng rooms
public class DeckService
{
    private readonly ApplicationDbContext _db;
    public DeckService(ApplicationDbContext db) => _db = db;

    // GET DECK
    // price + category -> distance -> shuffle
    public async Task<List<Venue>> GetDeckAsync(FilterViewModel f, int seed)
    {
        // FILTER SA DATABASE
        // price tsaka category, sql server na ang gagawa nito (mas mabilis)
        var query = _db.Venues.Where(v => v.PriceTier <= f.MaxPriceTier);
        if (f.Category.HasValue)
        {
            var category = f.Category.Value;
            query = query.Where(v => v.Category == category);
        }

        // naka-OrderBy by Id para pare-pareho yung simula bago i-shuffle
        var venues = await query.OrderBy(v => v.Id).ToListAsync();

        // FILTER SA DISTANCE
        // dito na sa c# kasi di kaya i-translate ng ef yung formula papuntang sql
        venues = venues
            .Where(v => DistanceKm(f.Lat, f.Lng, v.Lat, v.Lng) <= f.RadiusKm)
            .ToList();

        // SHUFFLE
        Shuffle(venues, seed);
        return venues;
    }

    // SHUFFLE
    // parehong seed = parehong order, kaya iisa yung deck ng lahat sa isang room
    // fisher-yates: mula sa dulo, ipagpalit bawat item sa random na item bago o mismo sa kanya
    public static void Shuffle<T>(List<T> list, int seed)
    {
        var rng = new Random(seed);
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // DISTANCE
    // haversine formula, binibigay yung straight-line na layo (km) ng dalawang point
    public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        // radius ng earth in km
        const double R = 6371;

        // degrees -> radians muna bago gamitin sa sin/cos
        double dLat = ToRadians(lat2 - lat1);
        double dLng = ToRadians(lng2 - lng1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                 + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
                 * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}
