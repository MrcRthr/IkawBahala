using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Tests;

// TEST DATABASE
// in-memory na database, bago bawat test (random na pangalan) kaya hindi nagagalaw yung totoong sql server
public static class TestDb
{
    public static ApplicationDbContext Create() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    // mabilis na paggawa ng place para sa tests
    public static Venue Venue(string name, Category category = Category.FastFood, int price = 1,
        double lat = FilterViewModel.DefaultLat, double lng = FilterViewModel.DefaultLng) => new()
    {
        Name = name,
        Category = category,
        PriceTier = price,
        Lat = lat,
        Lng = lng,
        Address = name + " address",
        Description = name + " description"
    };

    // room na nagswi-swipe na, kasama yung mga member (u1, u2, ...)
    public static async Task<Room> SwipingRoomAsync(ApplicationDbContext db, int members, params Venue[] venues)
    {
        db.Venues.AddRange(venues);
        for (int i = 1; i <= members; i++)
            db.Users.Add(new AppUser { Id = $"u{i}", UserName = $"u{i}@test", DisplayName = $"User {i}" });

        var room = new Room { Code = "TEST01", HostId = "u1", Status = RoomStatus.Swiping };
        for (int i = 1; i <= members; i++) room.Members.Add(new RoomMember { UserId = $"u{i}" });
        db.Rooms.Add(room);
        await db.SaveChangesAsync();
        return room;
    }
}
