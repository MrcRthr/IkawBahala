using IkawBahala.Data;
using IkawBahala.Hubs;
using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Controllers;

// OWNER: lead (steps 7 & 8, fixes 11, 13, 17.4, 19.2)
// FLOW: create -> lobby -> start -> swipe (vote ... finish) -> result (-> revote or end voting)
// NOTE: lobby, swipe and result need ViewBag.Code and ViewBag.State = $"{room.Status}-{room.Round}" (fixes 13)
[Authorize]
public class RoomController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<AppUser> _users;
    private readonly DeckService _deck;
    private readonly MatchService _match;
    private readonly IHubContext<RoomHub> _hub;

    public RoomController(ApplicationDbContext db, UserManager<AppUser> users,
        DeckService deck, MatchService match, IHubContext<RoomHub> hub)
    { _db = db; _users = users; _deck = deck; _match = match; _hub = hub; }

    // CREATE
    [HttpGet]
    public IActionResult Create() => View(new CreateRoomViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRoomViewModel f)
    {
        // TODO
        // check ModelState, make a unique code with NewCode(), save the room (with MaxMembers)
        // add the host as a member too, then go to the lobby
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 19.2");
    }

    // JOIN
    [HttpGet]
    public IActionResult Join(string? code) { ViewBag.Code = code; return View(); }

    // c# won't allow two Join(string) methods, so this one has a different name
    // [ActionName] keeps the url as POST /Room/Join (fixes #20)
    [HttpPost, ValidateAntiForgeryToken, ActionName("Join")]
    public async Task<IActionResult> JoinPost(string code)
    {
        // TODO
        // find the room, then handle "not found", "already started" and "room is full"
        // add the member, send "MemberJoined", go to the lobby
        await Task.CompletedTask;
        throw new NotImplementedException("step 7.1");
    }

    // LOBBY
    public async Task<IActionResult> Lobby(string code)
    {
        // TODO
        // load the room with Members + User, redirect if it already started
        // set ViewBag.IsHost, then return View(room)
        await Task.CompletedTask;
        throw new NotImplementedException("step 7.1");
    }

    // START (host only)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(string code)
    {
        // TODO
        // only the host, needs at least 2 members, set Status = Swiping, send "SwipingStarted"
        await Task.CompletedTask;
        throw new NotImplementedException("step 7.1");
    }

    // SWIPE PAGE
    public async Task<IActionResult> Swipe(string code)
    {
        // TODO
        // round 1 = the normal deck from DeckService (seed = room.Id)
        // revote = only the tied places
        // skip anything this person already swiped this round
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 17.4");
    }

    // VOTE (called by fetch)
    [HttpPost]
    public async Task<IActionResult> Vote([FromBody] SwipeDto dto)
    {
        // TODO
        // members only, call RecordSwipeAsync, send "ResultReady" if it's a match
        await Task.CompletedTask;
        throw new NotImplementedException("step 8.6");
    }

    // FINISH (called by fetch when someone hits the end of the deck)
    [HttpPost]
    public async Task<IActionResult> Finish(string code)
    {
        // TODO
        // members only, call FinishAsync, send "ResultReady" once the room isn't Swiping anymore
        await Task.CompletedTask;
        throw new NotImplementedException("step 8.6");
    }

    // STATUS (room.js checks this every few seconds as a backup)
    [HttpGet]
    public async Task<IActionResult> Status(string code)
    {
        // TODO
        // return { status, state = "Status-Round" }
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 13");
    }

    // RESULT
    public async Task<IActionResult> Result(string code)
    {
        // TODO
        // build a ResultViewModel, and if it's a tie, fill Tied with each place + its distance
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 17.4");
    }

    // TIE: VOTE AGAIN (host only)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Revote(string code)
    {
        // TODO
        // Round++, Status = Swiping, reset everyone's Finished, send "SwipingStarted"
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 17.4");
    }

    // TIE: NO MORE VOTING (host only)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EndVoting(string code)
    {
        // TODO
        // Status = TieEnded, send "ResultReady"
        await Task.CompletedTask;
        throw new NotImplementedException("fixes 17.4");
    }

    // HELPERS

    // is this person in the room?
    private Task<bool> IsMemberAsync(int roomId, string userId) =>
        _db.RoomMembers.AnyAsync(m => m.RoomId == roomId && m.UserId == userId);

    // shows the join page again with an error message
    private IActionResult JoinError(string code, string message)
    {
        ModelState.AddModelError("", message);
        ViewBag.Code = code;
        return View("Join");
    }

    // makes a 6-character room code
    // no 0/O or 1/I so people don't mix them up
    private static string NewCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        // TODO
        // pick 6 random characters from chars using Random.Shared
        throw new NotImplementedException("step 7.1");
    }
}
