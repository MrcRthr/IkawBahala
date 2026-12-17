using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Mvc;

namespace IkawBahala.Controllers;

// SOLO MODE
// kahit sino pwede (no login), tsaka walang sine-save sa db
// FLOW: pili ng filters -> list ng places (nearest first) -> "ikaw bahala" random pick
public class SoloController : Controller
{
    private readonly IDeckService _deck;
    public SoloController(IDeckService deck) => _deck = deck;

    // LIST
    // GET /Solo?Category=Cafe&MaxPriceTier=2&Lat=..&Lng=..
    // GET form yung filters kaya pwede i-refresh o i-share yung link
    [HttpGet]
    public async Task<IActionResult> Index(SoloViewModel m)
    {
        m.Places = await _deck.GetNearestAsync(m);
        return View(m);
    }
}
