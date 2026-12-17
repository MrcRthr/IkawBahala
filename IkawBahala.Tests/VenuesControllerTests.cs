using IkawBahala.Controllers;
using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace IkawBahala.Tests;

// VENUES CONTROLLER TESTS
// yung admin pages: tamang view, redirect pag success, error pag mali
[TestFixture]
public class VenuesControllerTests
{
    // controller na may in-memory db tsaka TempData (para sa success message)
    private static VenuesController NewController(Data.ApplicationDbContext db) => new(new VenueService(db))
    {
        TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempData())
    };

    [Test]
    public async Task Create_ValidVenue_SavesAndRedirectsToIndex()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var controller = NewController(db);

        // ACT
        var result = await controller.Create(TestDb.Venue("Potato Corner"));

        // ASSERT
        var redirect = result as RedirectToActionResult;
        Assert.That(redirect?.ActionName, Is.EqualTo(nameof(VenuesController.Index)));
        Assert.That(db.Venues.Count(), Is.EqualTo(1));
        Assert.That(controller.TempData["Message"], Is.Not.Null);
    }

    [Test]
    public async Task Create_InvalidModel_ReturnsFormAgain()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var controller = NewController(db);
        controller.ModelState.AddModelError("Name", "Required");

        // ACT
        var result = await controller.Create(TestDb.Venue(""));

        // ASSERT
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(db.Venues.Any(), Is.False);
    }

    [Test]
    public async Task Create_Duplicate_ShowsError()
    {
        // ARRANGE
        using var db = TestDb.Create();
        db.Venues.Add(TestDb.Venue("KFC"));
        await db.SaveChangesAsync();
        var controller = NewController(db);

        // ACT
        var result = await controller.Create(TestDb.Venue("kfc"));

        // ASSERT
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.ContainsKey("Name"), Is.True);
        Assert.That(db.Venues.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task Edit_UnknownId_ReturnsNotFound()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var controller = NewController(db);

        // ACT
        var result = await controller.Edit(123);

        // ASSERT
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task DeleteConfirmed_RemovesVenue()
    {
        // ARRANGE
        using var db = TestDb.Create();
        var venue = TestDb.Venue("Shakey's");
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        var controller = NewController(db);

        // ACT
        var result = await controller.DeleteConfirmed(venue.Id);

        // ASSERT
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(db.Venues.Any(), Is.False);
    }

    // TempData na walang sine-save kahit saan, pang-test lang
    private class FakeTempData : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
