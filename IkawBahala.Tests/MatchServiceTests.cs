using IkawBahala.Models;
using IkawBahala.Services;

namespace IkawBahala.Tests;

// MATCH SERVICE TESTS
// yung rules: unanimous match, most likes, tie, no match, tsaka revote
[TestFixture]
public class MatchServiceTests
{
    [Test]
    public async Task RecordSwipe_EveryoneLikesSamePlace_MatchesRightAway()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var jollibee = TestDb.Venue("Jollibee");
        var room = await TestDb.SwipingRoomAsync(db, 2, jollibee);
        var service = new MatchService(db);

        // ACT
        var first = await service.RecordSwipeAsync(room, "u1", jollibee.Id, liked: true);
        var second = await service.RecordSwipeAsync(room, "u2", jollibee.Id, liked: true);

        // ASSERT
        Assert.That(first, Is.Null);
        Assert.That(second, Is.EqualTo(jollibee.Id));
        Assert.That(room.Status, Is.EqualTo(RoomStatus.Matched));
        Assert.That(room.MatchedVenueId, Is.EqualTo(jollibee.Id));
    }

    [Test]
    public async Task RecordSwipe_SameSwipeTwice_SavesOnlyOnce()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var mcdo = TestDb.Venue("McDonald's");
        var room = await TestDb.SwipingRoomAsync(db, 2, mcdo);
        var service = new MatchService(db);

        // ACT
        await service.RecordSwipeAsync(room, "u1", mcdo.Id, liked: true);
        await service.RecordSwipeAsync(room, "u1", mcdo.Id, liked: true);

        // ASSERT
        Assert.That(db.Swipes.Count(), Is.EqualTo(1));
        Assert.That(room.Status, Is.EqualTo(RoomStatus.Swiping));
    }

    [Test]
    public async Task Finish_OnePlaceHasMostLikes_IsMatched()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var a = TestDb.Venue("A");
        var b = TestDb.Venue("B");
        var room = await TestDb.SwipingRoomAsync(db, 3, a, b);
        var service = new MatchService(db);
        await service.RecordSwipeAsync(room, "u1", a.Id, true);
        await service.RecordSwipeAsync(room, "u2", a.Id, true);
        await service.RecordSwipeAsync(room, "u3", b.Id, true);

        // ACT
        foreach (var u in new[] { "u1", "u2", "u3" }) await service.FinishAsync(room, u);

        // ASSERT
        Assert.That(room.Status, Is.EqualTo(RoomStatus.Matched));
        Assert.That(room.MatchedVenueId, Is.EqualTo(a.Id));
    }

    [Test]
    public async Task Finish_TwoPlacesSameLikes_IsTie()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var a = TestDb.Venue("A");
        var b = TestDb.Venue("B");
        var room = await TestDb.SwipingRoomAsync(db, 2, a, b);
        var service = new MatchService(db);
        await service.RecordSwipeAsync(room, "u1", a.Id, true);
        await service.RecordSwipeAsync(room, "u2", b.Id, true);

        // ACT
        await service.FinishAsync(room, "u1");
        await service.FinishAsync(room, "u2");

        // ASSERT
        Assert.That(room.Status, Is.EqualTo(RoomStatus.Tie));
        Assert.That(await service.GetTiedVenueIdsAsync(room.Id, room.Round), Is.EquivalentTo(new[] { a.Id, b.Id }));
    }

    [Test]
    public async Task Finish_NobodyLikedAnything_IsNoMatch()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var a = TestDb.Venue("A");
        var room = await TestDb.SwipingRoomAsync(db, 2, a);
        var service = new MatchService(db);
        await service.RecordSwipeAsync(room, "u1", a.Id, false);
        await service.RecordSwipeAsync(room, "u2", a.Id, false);

        // ACT
        await service.FinishAsync(room, "u1");
        await service.FinishAsync(room, "u2");

        // ASSERT
        Assert.That(room.Status, Is.EqualTo(RoomStatus.NoMatch));
        Assert.That(room.MatchedVenueId, Is.Null);
    }

    [Test]
    public async Task Finish_NotEveryoneDone_StaysSwiping()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var a = TestDb.Venue("A");
        var room = await TestDb.SwipingRoomAsync(db, 2, a);
        var service = new MatchService(db);
        await service.RecordSwipeAsync(room, "u1", a.Id, true);

        // ACT
        await service.FinishAsync(room, "u1");

        // ASSERT
        Assert.That(room.Status, Is.EqualTo(RoomStatus.Swiping));
    }

    [Test]
    public async Task GetTiedVenueIds_RevoteWithNoLikes_KeepsOldTie()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var a = TestDb.Venue("A");
        var b = TestDb.Venue("B");
        var room = await TestDb.SwipingRoomAsync(db, 2, a, b);
        var service = new MatchService(db);
        await service.RecordSwipeAsync(room, "u1", a.Id, true);
        await service.RecordSwipeAsync(room, "u2", b.Id, true);
        // revote: round 2, walang nag-like
        room.Round = 2;
        await service.RecordSwipeAsync(room, "u1", a.Id, false);
        await service.RecordSwipeAsync(room, "u2", b.Id, false);

        // ACT
        var tied = await service.GetTiedVenueIdsAsync(room.Id, 2);

        // ASSERT
        Assert.That(tied, Is.EquivalentTo(new[] { a.Id, b.Id }));
    }
}
