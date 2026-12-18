using System.Globalization;
using System.Security.Cryptography;
using CsvHelper;
using CsvHelper.Configuration;
using IkawBahala.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// SEEDER
// tuwing magsi-start yung app:
// 1. ina-apply yung migrations
// 2. pinapareho yung Venues table sa Data/venues.csv, PERO kung nagbago lang yung csv
//    para hindi mabura yung mga edit sa "Manage places" tuwing restart
// 3. gumagawa ng Admin role tsaka admin account (galing appsettings.json)
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    private const string CsvHashKey = "VenuesCsvHash";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var env = sp.GetRequiredService<IWebHostEnvironment>();
        var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        // ina-apply yung mga bagong migration para updated db ng lahat
        await db.Database.MigrateAsync();

        await SyncVenuesAsync(db, Path.Combine(env.ContentRootPath, "Data", "venues.csv"), log);
        await SeedAdminAsync(sp, log);
    }

    // VENUES SYNC
    // kaya pag may bagong csv, git pull + run lang, kita na agad ng lahat (wala nang database drop)
    private static async Task SyncVenuesAsync(ApplicationDbContext db, string csvPath, ILogger log)
    {
        // fingerprint ng csv, kung pareho sa huling sync wala nang gagawin
        var hash = Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(csvPath)));
        var saved = await db.AppSettings.FindAsync(CsvHashKey);
        if (saved?.Value == hash) return;

        var fromCsv = ReadCsv(csvPath);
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

        // tandaan yung fingerprint para sa susunod na start
        if (saved == null) db.AppSettings.Add(new AppSetting { Key = CsvHashKey, Value = hash });
        else saved.Value = hash;

        await db.SaveChangesAsync();
        log.LogInformation("Venues synced from venues.csv: {Added} added, {Updated} updated, {Removed} removed",
            added, updated, removed.Count);
    }

    // ADMIN
    // gagawa ng Admin role, tapos yung account sa appsettings.json "Admin" section gagawing admin
    // kung may account na sa email na 'yon, gagawin lang siyang admin (hindi papalitan yung password)
    private static async Task SeedAdminAsync(IServiceProvider sp, ILogger log)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<AppUser>>();
        var config = sp.GetRequiredService<IConfiguration>();

        if (!await roles.RoleExistsAsync(AdminRole))
            await roles.CreateAsync(new IdentityRole(AdminRole));

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var admin = await users.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = config["Admin:DisplayName"] ?? "Admin"
            };
            var result = await users.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                log.LogWarning("Could not create the admin account: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }
            log.LogInformation("Admin account created: {Email}", email);
        }

        if (!await users.IsInRoleAsync(admin, AdminRole))
            await users.AddToRoleAsync(admin, AdminRole);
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
