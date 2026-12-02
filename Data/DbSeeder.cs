using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// TASK: i-load yung Data/venues.csv papunta sa Venues table (tapusin yung TODO sa baba)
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

        // TODO
        // basahin yung csv sa `path` gamit CsvHelper (CultureInfo.InvariantCulture,
        // HeaderValidated = null tsaka MissingFieldFound = null kasi walang Id column yung csv),
        // i-add yung venues sa db.Venues, tapos SaveChangesAsync()
    }
}
