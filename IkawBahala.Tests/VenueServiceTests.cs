using IkawBahala.Models;
using IkawBahala.Services;

namespace IkawBahala.Tests;

// VENUE SERVICE TESTS
// yung CRUD ng places (admin)
[TestFixture]
public class VenueServiceTests
{
    [Test]
    public async Task CreateAsync_AddsVenue_AndTrimsText()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var service = new VenueService(db);
        var venue = TestDb.Venue("  Zagu  ");
        venue.Webpage = "   ";

        // ACT
        await service.CreateAsync(venue);

        // ASSERT
        var saved = db.Venues.Single();
        Assert.That(saved.Name, Is.EqualTo("Zagu"));
        Assert.That(saved.Webpage, Is.Null);
    }

    [Test]
    public async Task GetAllAsync_SearchAndCategory_FiltersList()
    {
        // ARRANGE
        using var db = TestDb.Create();
        db.Venues.AddRange(
            TestDb.Venue("Jollibee Sta. Mesa", Category.FastFood),
            TestDb.Venue("Jollibee Cafe", Category.Cafe),
            TestDb.Venue("KFC", Category.FastFood));
        await db.SaveChangesAsync();
        var service = new VenueService(db);

        // ACT
        var result = await service.GetAllAsync("jollibee", Category.FastFood);

        // ASSERT
        Assert.That(result.Select(v => v.Name), Is.EqualTo(new[] { "Jollibee Sta. Mesa" }));
    }

    [Test]
    public async Task ExistsAsync_SameNameDifferentCase_IsTrue()
    {
        // ARRANGE
        using var db = TestDb.Create();
        db.Venues.Add(TestDb.Venue("Starbucks", Category.Cafe));
        await db.SaveChangesAsync();
        var service = new VenueService(db);

        // ACT
        var exists = await service.ExistsAsync("STARBUCKS", Category.Cafe);
        var otherCategory = await service.ExistsAsync("Starbucks", Category.StudyHub);

        // ASSERT
        Assert.That(exists, Is.True);
        Assert.That(otherCategory, Is.False);
    }

    [Test]
    public async Task UpdateAsync_ChangesFields()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var venue = TestDb.Venue("Old Name");
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        var service = new VenueService(db);
        var edited = TestDb.Venue("New Name", Category.Cafe, 2);
        edited.Id = venue.Id;

        // ACT
        var ok = await service.UpdateAsync(edited);

        // ASSERT
        Assert.That(ok, Is.True);
        var saved = await service.GetAsync(venue.Id);
        Assert.That(saved!.Name, Is.EqualTo("New Name"));
        Assert.That(saved.Category, Is.EqualTo(Category.Cafe));
        Assert.That(saved.PriceTier, Is.EqualTo(2));
    }

    [Test]
    public async Task UpdateAsync_MissingVenue_ReturnsFalse()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var service = new VenueService(db);
        var ghost = TestDb.Venue("Ghost");
        ghost.Id = 999;

        // ACT
        var ok = await service.UpdateAsync(ghost);

        // ASSERT
        Assert.That(ok, Is.False);
    }

    [Test]
    public async Task DeleteAsync_RemovesVenue_AndRoomsThatUsedIt()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var venue = TestDb.Venue("Mang Inasal");
        var room = await TestDb.SwipingRoomAsync(db, 2, venue);
        db.Swipes.Add(new Swipe { RoomId = room.Id, UserId = "u1", VenueId = venue.Id, Liked = true });
        await db.SaveChangesAsync();
        var service = new VenueService(db);

        // ACT
        var count = await service.CountRoomsUsingAsync(venue.Id);
        var ok = await service.DeleteAsync(venue.Id);

        // ASSERT
        Assert.That(count, Is.EqualTo(1));
        Assert.That(ok, Is.True);
        Assert.That(db.Venues.Any(), Is.False);
        Assert.That(db.Rooms.Any(), Is.False);
    }
}
