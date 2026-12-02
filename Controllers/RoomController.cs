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

// TASK: punan lahat ng action sa baba para gumana yung room mula create hanggang result
// FLOW: create -> lobby -> start -> swipe (vote ... finish) -> result (-> revote o end voting)
// NOTE: kailangan ng lobby, swipe tsaka result yung ViewBag.Code at ViewBag.State = $"{room.Status}-{room.Round}"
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
        // i-check ModelState, gawa ng unique code gamit NewCode(), i-save yung room (kasama MaxMembers)
        // isama na rin yung host as member, tapos punta sa lobby
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // JOIN
    [HttpGet]
    public IActionResult Join(string? code) { ViewBag.Code = code; return View(); }

    // bawal sa c# yung dalawang Join(string), kaya iba yung pangalan nito
    // pero dahil sa [ActionName], POST /Room/Join pa rin yung url
    [HttpPost, ValidateAntiForgeryToken, ActionName("Join")]
    public async Task<IActionResult> JoinPost(string code)
    {
        // TODO
        // hanapin yung room, tapos i-handle yung "not found", "already started" tsaka "room is full"
        // i-add yung member, i-send "MemberJoined", punta sa lobby
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // LOBBY
    public async Task<IActionResult> Lobby(string code)
    {
        // TODO
        // i-load yung room kasama Members + User, i-redirect kung nag-start na
        // i-set ViewBag.IsHost, tapos return View(room)
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // START (host lang)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(string code)
    {
        // TODO
        // host lang pwede, dapat at least 2 members, gawing Swiping yung Status, i-send "SwipingStarted"
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // SWIPE PAGE
    public async Task<IActionResult> Swipe(string code)
    {
        // TODO
        // round 1 = yung normal na deck galing DeckService (seed = room.Id)
        // revote = yung mga tied place lang
        // laktawan yung na-swipe na ng taong 'to ngayong round
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // VOTE (tinatawag ng fetch)
    [HttpPost]
    public async Task<IActionResult> Vote([FromBody] SwipeDto dto)
    {
        // TODO
        // members lang, tawagin RecordSwipeAsync, i-send "ResultReady" kung match
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // FINISH (tinatawag ng fetch pag naubos na yung deck ng isang tao)
    [HttpPost]
    public async Task<IActionResult> Finish(string code)
    {
        // TODO
        // members lang, tawagin FinishAsync, i-send "ResultReady" pag hindi na Swiping yung room
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // STATUS (chine-check 'to ng room.js every few seconds bilang backup)
    [HttpGet]
    public async Task<IActionResult> Status(string code)
    {
        // TODO
        // i-return { status, state = "Status-Round" }
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // RESULT
    public async Task<IActionResult> Result(string code)
    {
        // TODO
        // gawa ng ResultViewModel, tapos kung tie, punan yung Tied ng bawat place + layo nito
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // TIE: VOTE AGAIN (host lang)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Revote(string code)
    {
        // TODO
        // Round++, Status = Swiping, i-reset yung Finished ng lahat, i-send "SwipingStarted"
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // TIE: NO MORE VOTING (host lang)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EndVoting(string code)
    {
        // TODO
        // Status = TieEnded, i-send "ResultReady"
        await Task.CompletedTask;
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }

    // HELPERS

    // member ba 'tong tao sa room?
    private Task<bool> IsMemberAsync(int roomId, string userId) =>
        _db.RoomMembers.AnyAsync(m => m.RoomId == roomId && m.UserId == userId);

    // ibabalik sa join page na may error message
    private IActionResult JoinError(string code, string message)
    {
        ModelState.AddModelError("", message);
        ViewBag.Code = code;
        return View("Join");
    }

    // gumagawa ng 6-character na room code
    // walang 0/O tsaka 1/I para hindi malito yung mga tao
    private static string NewCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        // TODO
        // pumili ng 6 random characters galing sa chars gamit Random.Shared
        throw new NotImplementedException("di pa tapos, tingnan yung TODO sa taas");
    }
}
