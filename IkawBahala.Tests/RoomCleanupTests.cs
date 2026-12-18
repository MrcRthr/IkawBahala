using IkawBahala.Data;
using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace IkawBahala.Tests;

// ROOM CLEANUP
// lobby na 5 minutes na pero host pa lang ang nandoon = buburahin
public class RoomCleanupTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);

    private static async Task<ApplicationDbContext> DbWithRoomAsync(string code, int members, int minutesOld,
        RoomStatus status = RoomStatus.Lobby)
    {
        var db = TestDb.Create();
        for (int i = 1; i <= members; i++)
            db.Users.Add(new AppUser { Id = $"u{i}", UserName = $"u{i}@test", DisplayName = $"User {i}" });
        var room = new Room { Code = code, HostId = "u1", Status = status, CreatedAt = Now.AddMinutes(-minutesOld) };
        for (int i = 1; i <= members; i++) room.Members.Add(new RoomMember { UserId = $"u{i}" });
        db.Rooms.Add(room);
        await db.SaveChangesAsync();
        return db;
    }

    [Test]
    public async Task RemoveExpired_HostAloneFor5Minutes_RoomIsDeleted()
    {
        // Arrange
        var db = await DbWithRoomAsync("OLD001", members: 1, minutesOld: 6);

        // Act
        var removed = await new RoomCleanup(db).RemoveExpiredAsync(Now);

        // Assert
        Assert.That(removed, Is.EqualTo(new[] { "OLD001" }));
        Assert.That(await db.Rooms.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task RemoveExpired_RoomYoungerThan5Minutes_IsKept()
    {
        var db = await DbWithRoomAsync("NEW001", members: 1, minutesOld: 3);

        var removed = await new RoomCleanup(db).RemoveExpiredAsync(Now);

        Assert.That(removed, Is.Empty);
        Assert.That(await db.Rooms.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RemoveExpired_SomeoneJoined_IsKept()
    {
        var db = await DbWithRoomAsync("JOIN01", members: 2, minutesOld: 30);

        var removed = await new RoomCleanup(db).RemoveExpiredAsync(Now);

        Assert.That(removed, Is.Empty);
    }

    [Test]
    public async Task RemoveExpired_RoomAlreadyStarted_IsKept()
    {
        var db = await DbWithRoomAsync("DONE01", members: 1, minutesOld: 30, status: RoomStatus.Matched);

        var removed = await new RoomCleanup(db).RemoveExpiredAsync(Now);

        Assert.That(removed, Is.Empty);
    }
}
