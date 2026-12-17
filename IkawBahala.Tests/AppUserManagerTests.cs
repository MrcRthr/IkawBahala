using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace IkawBahala.Tests;

// APP USER MANAGER TESTS
// pag binura yung account, dapat matanggal din yung rooms/votes niya
[TestFixture]
public class AppUserManagerTests
{
    [Test]
    public async Task DeleteAsync_RemovesHostedRooms_AndOwnVotesElsewhere()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var place = TestDb.Venue("Jollibee");
        // room ni u1 (host), kasali si u2
        var hosted = await TestDb.SwipingRoomAsync(db, 2, place);
        // room ni u2, kasali si u1 na may vote
        var other = new Room { Code = "OTHER1", HostId = "u2", Status = RoomStatus.Swiping };
        other.Members.Add(new RoomMember { UserId = "u2" });
        other.Members.Add(new RoomMember { UserId = "u1" });
        other.Swipes.Add(new Swipe { UserId = "u1", VenueId = place.Id, Liked = true });
        db.Rooms.Add(other);
        await db.SaveChangesAsync();

        var manager = new AppUserManager(new UserStore<AppUser>(db), Options.Create(new IdentityOptions()),
            new PasswordHasher<AppUser>(), [], [], new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(), null!, NullLogger<UserManager<AppUser>>.Instance, db);
        var user = db.Users.Single(u => u.Id == "u1");

        // ACT
        var result = await manager.DeleteAsync(user);

        // ASSERT
        Assert.That(result.Succeeded, Is.True);
        Assert.That(db.Users.Any(u => u.Id == "u1"), Is.False);
        Assert.That(db.Rooms.Select(r => r.Code), Is.EqualTo(new[] { "OTHER1" }));
        Assert.That(db.RoomMembers.Any(m => m.UserId == "u1"), Is.False);
        Assert.That(db.Swipes.Any(s => s.UserId == "u1"), Is.False);
    }
}
