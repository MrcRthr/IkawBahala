using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Services;

// DECK SERVICE
// kumukuha ng places base sa filters
// rooms: GetDeckAsync (shuffled deck na may distance limit)
// solo: GetNearestAsync (list, nearest first, walang distance limit)
public class DeckService : IDeckService
{
    private readonly ApplicationDbContext _db;
    public DeckService(ApplicationDbContext db) => _db = db;

    // GET DECK (rooms)
    // price + category -> distance -> shuffle
    public async Task<List<Venue>> GetDeckAsync(FilterViewModel f, int seed)
    {
        // naka-OrderBy by Id para pare-pareho yung simula bago i-shuffle
        // rooms: "hanggang" sa budget pa rin (exactTier = false)
        var venues = await ByPriceAndCategory(f).OrderBy(v => v.Id).ToListAsync();

        // FILTER SA DISTANCE
        // dito na sa c# kasi di kaya i-translate ng ef yung formula papuntang sql
        venues = venues
            .Where(v => DistanceKm(f.Lat, f.Lng, v.Lat, v.Lng) <= f.RadiusKm)
            .ToList();

        // SHUFFLE
        Shuffle(venues, seed);
        return venues;
    }

    // GET NEAREST (solo)
    // price + category lang, tapos sort by layo (pinakamalapit sa taas)
    public async Task<List<SoloPlace>> GetNearestAsync(FilterViewModel f)
    {
        // solo: exact na tier (exactTier = true), kaya ₱₱ ay hindi na kasama yung ₱
        var venues = await ByPriceAndCategory(f, exactTier: true).ToListAsync();

        // pag pareho yung layo, by name na lang para di gumagalaw yung order
        return venues
            .Select(v => new SoloPlace(v, DistanceKm(f.Lat, f.Lng, v.Lat, v.Lng)))
            .OrderBy(p => p.DistanceKm)
            .ThenBy(p => p.Venue.Name)
            .ToList();
    }

    // FILTER SA DATABASE
    // price tsaka category, sql server na ang gagawa nito (mas mabilis)
    // exactTier = true: tier 1 at 2 ay eksaktong tier lang, tier 3 (any price) ay lahat pa rin
    // exactTier = false: lahat ng tier hanggang sa budget (dating gawi, para sa rooms)
    private IQueryable<Venue> ByPriceAndCategory(FilterViewModel f, bool exactTier = false)
    {
        var tier = f.MaxPriceTier;
        var query = (exactTier && tier < 3)
            ? _db.Venues.Where(v => v.PriceTier == tier)
            : _db.Venues.Where(v => v.PriceTier <= tier);

        if (f.Category.HasValue)
        {
            var category = f.Category.Value;
            query = query.Where(v => v.Category == category);
        }
        return query;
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