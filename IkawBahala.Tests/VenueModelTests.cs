using System.ComponentModel.DataAnnotations;
using IkawBahala.Models;

namespace IkawBahala.Tests;

// VENUE MODEL TESTS
// photo/webpage links, category names, tsaka validation rules
[TestFixture]
public class VenueModelTests
{
    [TestCase(null, "/images/placeholder.svg")]
    [TestCase("Jollibee", "/images/placeholder.svg")]
    [TestCase("/images/venues/kfc.jpg", "/images/venues/kfc.jpg")]
    [TestCase("https://example.com/a.jpg", "https://example.com/a.jpg")]
    public void PhotoUrl_UsesPlaceholderUnlessRealPath(string? imageUrl, string expected)
    {
        // ARRANGE
        var venue = TestDb.Venue("Test");
        venue.ImageUrl = imageUrl;

        // ACT
        var url = venue.PhotoUrl;

        // ASSERT
        Assert.That(url, Is.EqualTo(expected));
    }

    [Test]
    public void WebpageUrl_DomainOnly_AddsHttps()
    {
        // ARRANGE
        var venue = TestDb.Venue("KFC");
        venue.Webpage = "kfc.com.ph";

        // ACT
        var url = venue.WebpageUrl;

        // ASSERT
        Assert.That(url, Is.EqualTo("https://kfc.com.ph/"));
    }

    [Test]
    public void WebpageUrl_PageTitleOnly_FallsBackToGoogleSearch()
    {
        // ARRANGE
        var venue = TestDb.Venue("Sikhab");
        venue.Webpage = "Sikhab Facebook Page";

        // ACT
        var url = venue.WebpageUrl;

        // ASSERT
        Assert.That(url, Does.StartWith("https://www.google.com/search?q="));
        Assert.That(url, Does.Contain("Sikhab"));
    }

    [TestCase(Category.FastFood, "Fast Food")]
    [TestCase(Category.StudyHub, "Study Hub")]
    [TestCase(Category.Cafe, "Cafe")]
    [TestCase(Category.Activity, "Activities")]
    public void Category_DisplayName_IsReadable(Category category, string expected)
    {
        // ACT
        var name = category.DisplayName();

        // ASSERT
        Assert.That(name, Is.EqualTo(expected));
    }

    [Test]
    public void Validation_MissingNameAndBadPrice_HasErrors()
    {
        // ARRANGE
        var venue = TestDb.Venue("");
        venue.PriceTier = 5;
        var results = new List<ValidationResult>();

        // ACT
        var valid = Validator.TryValidateObject(venue, new ValidationContext(venue), results, validateAllProperties: true);

        // ASSERT
        Assert.That(valid, Is.False);
        Assert.That(results.SelectMany(r => r.MemberNames), Is.SupersetOf(new[] { "Name", "PriceTier" }));
    }

    [Test]
    public void Validation_GoodVenue_HasNoErrors()
    {
        // ARRANGE
        var venue = TestDb.Venue("Jollibee");
        var results = new List<ValidationResult>();

        // ACT
        var valid = Validator.TryValidateObject(venue, new ValidationContext(venue), results, validateAllProperties: true);

        // ASSERT
        Assert.That(valid, Is.True);
    }
}
