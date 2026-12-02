using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Mvc;

namespace IkawBahala.Controllers;

// OWNER: member 2 (step 6)
// solo mode, anyone can use it (no login), and nothing gets saved to the db
// FLOW: filters -> swipe -> shortlist -> "ikaw bahala" random pick
public class SoloController : Controller
{
    private readonly DeckService _deck;
    public SoloController(DeckService deck) => _deck = deck;

    // FILTER FORM
    // GET /Solo
    [HttpGet]
    public IActionResult Index() => View(new FilterViewModel());

    // DECK (refresh / back button)
    // GET /Solo/Deck just sends you back to the filters (fixes #7)
    [HttpGet]
    public IActionResult Deck() => RedirectToAction(nameof(Index));

    // DECK
    // POST /Solo/Deck builds the deck and shows the swipe page
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deck(FilterViewModel f)
    {
        // TODO
        // var venues = await _deck.GetDeckAsync(f, Environment.TickCount); then return View(venues)
        await Task.CompletedTask;
        throw new NotImplementedException("step 6.1");
    }
}
