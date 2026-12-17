using IkawBahala.Models;
using IkawBahala.Services;

namespace IkawBahala.Tests;

// DECK SERVICE TESTS
// distance, shuffle, tsaka yung filters ng rooms at solo
[TestFixture]
public class DeckServiceTests
{
    [Test]
    public void DistanceKm_SamePoint_IsZero()
    {
        // ARRANGE
        double lat = 14.5986, lng = 121.0108;

        // ACT
        var km = DeckService.DistanceKm(lat, lng, lat, lng);

        // ASSERT
        Assert.That(km, Is.EqualTo(0).Within(0.0001));
    }

    [Test]
    public void DistanceKm_PupToQuiapo_IsAboutTwoKm()
    {
        // ARRANGE
        // pup sta. mesa tsaka quiapo church, mga 2.4 km yung layo
        double pupLat = 14.5986, pupLng = 121.0108, quiapoLat = 14.5986, quiapoLng = 120.9837;

        // ACT
        var km = DeckService.DistanceKm(pupLat, pupLng, quiapoLat, quiapoLng);

        // ASSERT
        Assert.That(km, Is.InRange(2.7, 3.1));
    }

    [Test]
    public void Shuffle_SameSeed_GivesSameOrder()
    {
        // ARRANGE
        var a = Enumerable.Range(1, 20).ToList();
        var b = Enumerable.Range(1, 20).ToList();

        // ACT
        DeckService.Shuffle(a, 42);
        DeckService.Shuffle(b, 42);

        // ASSERT
        Assert.That(a, Is.EqualTo(b));
    }

    [Test]
    public void Shuffle_KeepsAllItems()
    {
        // ARRANGE
        var list = Enumerable.Range(1, 20).ToList();

        // ACT
        DeckService.Shuffle(list, 7);

        // ASSERT
        Assert.That(list, Is.EquivalentTo(Enumerable.Range(1, 20)));
        Assert.That(list, Is.Not.EqualTo(Enumerable.Range(1, 20)));
    }

    [Test]
    public async Task GetDeckAsync_FiltersByPriceCategoryAndDistance()
    {
        // ARRANGE
        using var db = TestDb.Create();
        db.Venues.AddRange(
            TestDb.Venue("Cheap Near", Category.FastFood, 1),
            TestDb.Venue("Expensive Near", Category.FastFood, 3),
            TestDb.Venue("Cafe Near", Category.Cafe, 1),
            TestDb.Venue("Cheap Far", Category.FastFood, 1, lat: 14.70));
        await db.SaveChangesAsync();
        var service = new DeckService(db);
        var filters = new FilterViewModel { Category = Category.FastFood, MaxPriceTier = 2, RadiusKm = 5 };

        // ACT
        var deck = await service.GetDeckAsync(filters, seed: 1);

        // ASSERT
        Assert.That(deck.Select(v => v.Name), Is.EqualTo(new[] { "Cheap Near" }));
    }

    [Test]
    public async Task GetNearestAsync_SortsNearestFirst_AndIgnoresRadius()
    {
        // ARRANGE
        using var db = TestDb.Create();
        db.Venues.AddRange(
            TestDb.Venue("Far", lat: 14.70),
            TestDb.Venue("Near", lat: 14.599),
            TestDb.Venue("Middle", lat: 14.62));
        await db.SaveChangesAsync();
        var service = new DeckService(db);

        // ACT
        var places = await service.GetNearestAsync(new FilterViewModel { RadiusKm = 1 });

        // ASSERT
        Assert.That(places.Select(p => p.Venue.Name), Is.EqualTo(new[] { "Near", "Middle", "Far" }));
    }
}
