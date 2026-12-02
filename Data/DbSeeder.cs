using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// TASK: load Data/venues.csv into the Venues table (finish the TODO at the bottom)
// fills the Venues table from Data/venues.csv the first time the app runs
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        // applies any new migrations so everyone's db is up to date
        await db.Database.MigrateAsync();

        // already has venues? then we're done
        if (await db.Venues.AnyAsync()) return;

        var path = Path.Combine(env.ContentRootPath, "Data", "venues.csv");

        // TODO
        // read the csv at `path` with CsvHelper (use CultureInfo.InvariantCulture,
        // HeaderValidated = null and MissingFieldFound = null since the csv has no Id column),
        // add the venues to db.Venues, then SaveChangesAsync()
    }
}
