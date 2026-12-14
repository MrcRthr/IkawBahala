using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// SEEDER
// pinupuno nito yung Venues table galing sa Data/venues.csv sa unang takbo ng app
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        // ina-apply yung mga bagong migration para updated db ng lahat
        await db.Database.MigrateAsync();

        // may laman na yung venues? edi tapos na
        if (await db.Venues.AnyAsync()) return;

        var path = Path.Combine(env.ContentRootPath, "Data", "venues.csv");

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

        // READ
        // buksan yung file tapos gawing Venue objects bawat row
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);
        var venues = csv.GetRecords<Venue>().ToList();

        // SAVE
        // i-add lahat sa Venues table tapos i-save sa database
        db.Venues.AddRange(venues);
        await db.SaveChangesAsync();
    }
}
