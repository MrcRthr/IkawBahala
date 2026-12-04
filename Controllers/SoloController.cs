using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Mvc;

namespace IkawBahala.Controllers;

// SOLO MODE
// kahit sino pwede (no login), tsaka walang sine-save sa db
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
    // GET /Solo/Deck, ibabalik ka lang sa filters
    [HttpGet]
    public IActionResult Deck() => RedirectToAction(nameof(Index));

    // DECK
    // POST /Solo/Deck, gagawin yung deck tapos ipapakita yung swipe page
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deck(FilterViewModel f)
    {
        // TickCount yung seed para iba-iba yung order tuwing magsi-solo ka
        var venues = await _deck.GetDeckAsync(f, Environment.TickCount);
        return View(venues);
    }
}
