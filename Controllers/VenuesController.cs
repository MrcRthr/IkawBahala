using IkawBahala.Data;
using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IkawBahala.Controllers;

// MANAGE PLACES (admin lang)
// buong CRUD ng venues: list + search, details, add, edit, delete
// walang database code dito, nasa IVenueService lahat
// NOTE: pag pinalitan yung Data/venues.csv, yung csv ulit yung masusunod sa susunod na start
[Authorize(Roles = DbSeeder.AdminRole)]
public class VenuesController : Controller
{
    private readonly IVenueService _venues;
    public VenuesController(IVenueService venues) => _venues = venues;

    // READ: LIST
    // GET /Venues?search=jollibee&category=FastFood
    public async Task<IActionResult> Index(string? search, Category? category)
    {
        ViewBag.Search = search;
        ViewBag.Category = category;
        return View(await _venues.GetAllAsync(search, category));
    }

    // READ: ISA
    // GET /Venues/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var venue = await _venues.GetAsync(id);
        return venue == null ? NotFound() : View(venue);
    }

    // CREATE
    // GET /Venues/Create, may default na PUP location para hindi 0,0
    [HttpGet]
    public IActionResult Create() => View(new Venue
    {
        PriceTier = 1,
        Lat = FilterViewModel.DefaultLat,
        Lng = FilterViewModel.DefaultLng
    });

    // POST /Venues/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Venue venue)
    {
        if (ModelState.IsValid && await _venues.ExistsAsync(venue.Name, venue.Category))
            ModelState.AddModelError(nameof(Venue.Name), "A place with this name already exists in this category.");
        if (!ModelState.IsValid) return View(venue);

        await _venues.CreateAsync(venue);
        TempData["Message"] = $"{venue.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    // GET /Venues/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var venue = await _venues.GetAsync(id);
        return venue == null ? NotFound() : View(venue);
    }

    // POST /Venues/Edit/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Venue venue)
    {
        if (id != venue.Id) return BadRequest();
        if (ModelState.IsValid && await _venues.ExistsAsync(venue.Name, venue.Category, venue.Id))
            ModelState.AddModelError(nameof(Venue.Name), "A place with this name already exists in this category.");
        if (!ModelState.IsValid) return View(venue);

        if (!await _venues.UpdateAsync(venue)) return NotFound();
        TempData["Message"] = $"Changes to {venue.Name} were saved.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    // GET /Venues/Delete/5, confirm page muna (may warning kung may room na gumamit)
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var venue = await _venues.GetAsync(id);
        if (venue == null) return NotFound();
        ViewBag.RoomCount = await _venues.CountRoomsUsingAsync(id);
        return View(venue);
    }

    // POST /Venues/Delete/5
    [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venue = await _venues.GetAsync(id);
        if (venue == null || !await _venues.DeleteAsync(id)) return NotFound();
        TempData["Message"] = $"{venue.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
