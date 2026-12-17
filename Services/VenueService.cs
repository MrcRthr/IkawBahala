using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Services;

// VENUE SERVICE
// yung CRUD ng places, async lahat, tapos dito lang yung database code (wala sa controller)
public class VenueService : IVenueService
{
    private readonly ApplicationDbContext _db;
    public VenueService(ApplicationDbContext db) => _db = db;

    public async Task<List<Venue>> GetAllAsync(string? search = null, Category? category = null)
    {
        var query = _db.Venues.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // lowercase pareho para kahit "jollibee" o "JOLLIBEE" mahahanap
            var s = search.Trim().ToLower();
            query = query.Where(v => v.Name.ToLower().Contains(s) || v.Address.ToLower().Contains(s));
        }
        if (category.HasValue)
        {
            var c = category.Value;
            query = query.Where(v => v.Category == c);
        }

        return await query.OrderBy(v => v.Category).ThenBy(v => v.Name).ToListAsync();
    }

    public Task<Venue?> GetAsync(int id) =>
        _db.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

    public async Task<bool> ExistsAsync(string name, Category category, int? exceptId = null)
    {
        var n = name.Trim().ToLower();
        return await _db.Venues.AnyAsync(v => v.Name.ToLower() == n && v.Category == category
                                           && (exceptId == null || v.Id != exceptId));
    }

    public async Task CreateAsync(Venue venue)
    {
        Clean(venue);
        venue.Id = 0;
        _db.Venues.Add(venue);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Venue venue)
    {
        var existing = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venue.Id);
        if (existing == null) return false;

        Clean(venue);
        existing.Name = venue.Name;
        existing.Category = venue.Category;
        existing.PriceTier = venue.PriceTier;
        existing.Lat = venue.Lat;
        existing.Lng = venue.Lng;
        existing.Address = venue.Address;
        existing.Description = venue.Description;
        existing.ImageUrl = venue.ImageUrl;
        existing.Webpage = venue.Webpage;
        await _db.SaveChangesAsync();
        return true;
    }

    public Task<int> CountRoomsUsingAsync(int id) =>
        _db.Rooms.CountAsync(r => r.MatchedVenueId == id || r.Swipes.Any(s => s.VenueId == id));

    public async Task<bool> DeleteAsync(int id)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == id);
        if (venue == null) return false;

        // yung mga room na gumamit nito, tanggalin din (kasama members tsaka swipes, cascade)
        // kung hindi, haharangin ng database kasi naka-link pa sila
        var rooms = await _db.Rooms
            .Where(r => r.MatchedVenueId == id || r.Swipes.Any(s => s.VenueId == id))
            .ToListAsync();
        _db.Rooms.RemoveRange(rooms);
        _db.Venues.Remove(venue);
        await _db.SaveChangesAsync();
        return true;
    }

    // tanggalin yung sobrang space, tapos null yung mga optional na walang laman
    private static void Clean(Venue v)
    {
        v.Name = v.Name.Trim();
        v.Address = v.Address.Trim();
        v.Description = v.Description.Trim();
        v.ImageUrl = string.IsNullOrWhiteSpace(v.ImageUrl) ? null : v.ImageUrl.Trim();
        v.Webpage = string.IsNullOrWhiteSpace(v.Webpage) ? null : v.Webpage.Trim();
    }
}
