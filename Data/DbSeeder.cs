using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// SEEDER
// tuwing magsi-start yung app, pinapareho nito yung Venues table sa Data/venues.csv
// kaya pag may bagong csv, git pull + run lang, kita na agad ng lahat (wala nang database drop)
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        // ina-apply yung mga bagong migration para updated db ng lahat
        await db.Database.MigrateAsync();

        var fromCsv = ReadCsv(Path.Combine(env.ContentRootPath, "Data", "venues.csv"));
        var existing = await db.Venues.ToListAsync();

        // SYNC
        // pareho ng name + category = parehong place, i-update lang (same Id, kaya ok pa rin yung mga room)
        // bago sa csv = i-add, wala na sa csv = tanggalin
        var byKey = existing.GroupBy(Key).ToDictionary(g => g.Key, g => g.ToList());
        var kept = new HashSet<int>();
        int added = 0, updated = 0;

        foreach (var row in fromCsv)
        {
            var match = byKey.GetValueOrDefault(Key(row))?.FirstOrDefault(v => !kept.Contains(v.Id));
            if (match == null)
            {
                db.Venues.Add(row);
                added++;
                continue;
            }

            kept.Add(match.Id);
            if (CopyFields(row, match)) updated++;
        }

        // WALA NA SA CSV
        // tanggalin din yung mga room na gumamit nito (test rooms lang 'yan, iwas error sa foreign key)
        var removed = existing.Where(v => !kept.Contains(v.Id)).ToList();
        if (removed.Count > 0)
        {
            var ids = removed.Select(v => v.Id).ToList();
            var staleRooms = await db.Rooms
                .Where(r => (r.MatchedVenueId != null && ids.Contains(r.MatchedVenueId.Value))
                         || r.Swipes.Any(s => ids.Contains(s.VenueId)))
                .ToListAsync();
            db.Rooms.RemoveRange(staleRooms);
            db.Venues.RemoveRange(removed);
        }

        if (added + updated + removed.Count == 0) return;

        await db.SaveChangesAsync();
        log.LogInformation("Venues synced from venues.csv: {Added} added, {Updated} updated, {Removed} removed",
            added, updated, removed.Count);
    }

    // READ CSV
    // bawat row gagawing Venue
    private static List<Venue> ReadCsv(string path)
    {
        // SETTINGS
        // dot lagi yung decimal (14.5986), tsaka okay lang na walang Id column sa csv
        // pwede ring may dagdag na column na wala sa Venue, hindi papansinin
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null,
            // tanggalin yung sobrang space sa simula at dulo (hal. "Zagu ")
            TrimOptions = TrimOptions.Trim
        };

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);
        return csv.GetRecords<Venue>().ToList();
    }

    // paano natin malalaman na parehong place: pangalan (kahit iba yung laki ng letra) + category
    private static (string, Category) Key(Venue v) => (v.Name.Trim().ToLowerInvariant(), v.Category);

    // kopyahin yung bagong laman galing csv, true kung may nagbago
    private static bool CopyFields(Venue from, Venue to)
    {
        bool changed = to.Name != from.Name || to.PriceTier != from.PriceTier || to.Lat != from.Lat
            || to.Lng != from.Lng || to.Address != from.Address || to.Description != from.Description
            || to.ImageUrl != from.ImageUrl || to.Webpage != from.Webpage;

        to.Name = from.Name;
        to.PriceTier = from.PriceTier;
        to.Lat = from.Lat;
        to.Lng = from.Lng;
        to.Address = from.Address;
        to.Description = from.Description;
        to.ImageUrl = from.ImageUrl;
        to.Webpage = from.Webpage;
        return changed;
    }
}
