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

// ROOMS
// group mode: kailangan naka-login
// FLOW: create -> lobby -> start -> swipe (vote ... finish) -> result (-> revote o end voting)
// lobby, swipe tsaka result may ViewBag.Code at ViewBag.State = "Status-Round" para sa room.js
[Authorize]
public class RoomController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<AppUser> _users;
    private readonly IDeckService _deck;
    private readonly IMatchService _match;
    private readonly IHubContext<RoomHub> _hub;

    public RoomController(ApplicationDbContext db, UserManager<AppUser> users,
        IDeckService deck, IMatchService match, IHubContext<RoomHub> hub)
    { _db = db; _users = users; _deck = deck; _match = match; _hub = hub; }

    // CREATE
    // GET /Room/Create
    [HttpGet]
    public IActionResult Create() => View(new CreateRoomViewModel());

    // POST /Room/Create, gagawa ng room tapos ang host member na rin
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRoomViewModel f)
    {
        if (!ModelState.IsValid) return View(f);

        // walang place na pasok sa filters? sabihan na agad bago pa mag-invite
        if ((await _deck.GetDeckAsync(f, 0)).Count == 0)
        {
            ModelState.AddModelError("", "No places match these filters. Try a bigger distance or a higher budget.");
            return View(f);
        }

        // unique dapat yung code
        string code;
        do { code = NewCode(); } while (await _db.Rooms.AnyAsync(r => r.Code == code));

        var userId = _users.GetUserId(User)!;
        var room = new Room
        {
            Code = code,
            HostId = userId,
            MaxMembers = f.MaxMembers,
            Category = f.Category,
            MaxPriceTier = f.MaxPriceTier,
            RadiusKm = f.RadiusKm,
            Lat = f.Lat,
            Lng = f.Lng
        };
        room.Members.Add(new RoomMember { UserId = userId });
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Lobby), new { code });
    }

    // JOIN
    // GET /Room/Join?code=K7PQ2M (galing sa invite link, may laman na yung code box)
    [HttpGet]
    public IActionResult Join(string? code) { ViewBag.Code = code; return View(); }

    // bawal sa c# yung dalawang Join(string), kaya iba yung pangalan nito
    // pero dahil sa [ActionName], POST /Room/Join pa rin yung url
    [HttpPost, ValidateAntiForgeryToken, ActionName("Join")]
    public async Task<IActionResult> JoinPost(string code)
    {
        code = (code ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0) return JoinError(code, "Please enter a room code.");

        var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return JoinError(code, "No room found with that code.");

        var userId = _users.GetUserId(User)!;

        // member na? diretso na lang sa kung nasaan na yung room
        if (room.Members.Any(m => m.UserId == userId)) return GoToRoom(room);

        if (room.Status != RoomStatus.Lobby) return JoinError(code, "This room has already started.");
        if (room.Members.Count >= room.MaxMembers)
            return JoinError(code, $"This room is full ({room.MaxMembers} people).");

        var member = new RoomMember { UserId = userId };
        room.Members.Add(member);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // sabay na pinindot yung join (hal. double click), naka-join na siya
            return RedirectToAction(nameof(Lobby), new { code });
        }

        // SABAY NA NAG-JOIN SA HULING SLOT
        // yung naunang nag-join ang panalo, yung isa tatanggalin
        var allowed = await _db.RoomMembers.Where(m => m.RoomId == room.Id)
            .OrderBy(m => m.Id).Take(room.MaxMembers)
            .Select(m => m.Id).ToListAsync();
        if (!allowed.Contains(member.Id))
        {
            _db.RoomMembers.Remove(member);
            await _db.SaveChangesAsync();
            return JoinError(code, $"This room is full ({room.MaxMembers} people).");
        }

        var me = await _users.GetUserAsync(User);
        await _hub.Clients.Group(code).SendAsync("MemberJoined", me!.DisplayName);
        return RedirectToAction(nameof(Lobby), new { code });
    }

    // LOBBY
    // GET /Room/Lobby?code=K7PQ2M, sino na yung nandito, tapos start button ng host
    public async Task<IActionResult> Lobby(string code)
    {
        var room = await _db.Rooms
            .Include(r => r.Members).ThenInclude(m => m.User)
            .FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();

        var userId = _users.GetUserId(User)!;
        if (!room.Members.Any(m => m.UserId == userId)) return RedirectToAction(nameof(Join), new { code });
        if (room.Status != RoomStatus.Lobby) return GoToRoom(room);

        // pagkakasunod-sunod ng pag-join
        room.Members = room.Members.OrderBy(m => m.Id).ToList();

        ViewBag.IsHost = room.HostId == userId;
        SetRoomState(room);
        return View(room);
    }

    // START (host lang)
    // POST /Room/Start, sabay-sabay na pupunta sa swipe page lahat
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(string code)
    {
        var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();
        if (room.HostId != _users.GetUserId(User)) return Forbid();

        if (room.Status == RoomStatus.Lobby)
        {
            if (room.Members.Count < 2)
            {
                TempData["Error"] = "Wait for at least 1 more person to join.";
                return RedirectToAction(nameof(Lobby), new { code });
            }

            room.Status = RoomStatus.Swiping;
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(code).SendAsync("SwipingStarted");
        }
        return GoToRoom(room);
    }

    // SWIPE PAGE
    // GET /Room/Swipe?code=K7PQ2M
    // round 1 = yung normal na deck, revote = yung mga tied place lang
    public async Task<IActionResult> Swipe(string code)
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();

        var userId = _users.GetUserId(User)!;
        if (!await IsMemberAsync(room.Id, userId)) return RedirectToAction(nameof(Join), new { code });
        if (room.Status != RoomStatus.Swiping) return GoToRoom(room);

        // TRY AGAIN round (walang tie na pinanggalingan) = buong deck ulit, iba lang yung order
        var tiedIds = room.Round == 1 ? [] : await _match.GetTiedVenueIdsAsync(room.Id, room.Round - 1);
        bool fullDeck = tiedIds.Count == 0;

        List<Venue> deck;
        if (fullDeck)
        {
            // seed = room id, kaya pare-pareho yung order ng deck ng lahat
            var filters = new FilterViewModel
            {
                Category = room.Category,
                MaxPriceTier = room.MaxPriceTier,
                RadiusKm = room.RadiusKm,
                Lat = room.Lat,
                Lng = room.Lng
            };
            deck = await _deck.GetDeckAsync(filters, room.Round == 1 ? room.Id : room.Id * 31 + room.Round);
        }
        else
        {
            deck = await _db.Venues.Where(v => tiedIds.Contains(v.Id)).OrderBy(v => v.Id).ToListAsync();
            DeckService.Shuffle(deck, room.Id * 31 + room.Round);
        }

        // laktawan yung na-swipe na niya ngayong round (hal. nag-refresh siya)
        var done = await _db.Swipes
            .Where(s => s.RoomId == room.Id && s.Round == room.Round && s.UserId == userId)
            .Select(s => s.VenueId).ToListAsync();

        // para sa progress bar tsaka waiting screen (profile ng bawat isa)
        ViewBag.Round = room.Round;
        ViewBag.TieBreaker = !fullDeck;
        ViewBag.Total = deck.Count;
        ViewBag.Done = done.Count;
        ViewBag.People = await _db.RoomMembers
            .Where(m => m.RoomId == room.Id)
            .OrderBy(m => m.Id)
            .Select(m => new RoomPerson(m.Id, m.User.DisplayName, m.UserId == room.HostId, m.Finished))
            .ToListAsync();
        SetRoomState(room);
        return View(deck.Where(v => !done.Contains(v.Id)).ToList());
    }

    // VOTE (tinatawag ng fetch sa swipe page)
    // POST /Room/Vote, json { code, venueId, liked }
    // ibabalik { ready = true } pag tapos na yung botohan (may match na)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Vote([FromBody] SwipeDto dto)
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == dto.Code);
        if (room == null) return NotFound();

        var userId = _users.GetUserId(User)!;
        if (!await IsMemberAsync(room.Id, userId)) return StatusCode(StatusCodes.Status403Forbidden);

        // dapat nasa deck talaga yung place (iwas pekeng venue id)
        if (!await _db.Venues.AnyAsync(v => v.Id == dto.VenueId)) return BadRequest();

        bool wasSwiping = room.Status == RoomStatus.Swiping;
        await _match.RecordSwipeAsync(room, userId, dto.VenueId, dto.Liked);

        // ngayon lang natapos (dahil sa vote na 'to), sabihan lahat
        if (wasSwiping && room.Status != RoomStatus.Swiping)
            await _hub.Clients.Group(room.Code).SendAsync("ResultReady");

        return Ok(new { ready = room.Status != RoomStatus.Swiping });
    }

    // FINISH (tinatawag ng fetch pag naubos na yung deck ng isang tao)
    // POST /Room/Finish?code=K7PQ2M
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Finish(string code)
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();

        var userId = _users.GetUserId(User)!;
        if (!await IsMemberAsync(room.Id, userId)) return StatusCode(StatusCodes.Status403Forbidden);

        bool wasSwiping = room.Status == RoomStatus.Swiping;
        await _match.FinishAsync(room, userId);

        // para ma-check yung profile niya sa waiting screen ng iba
        var memberId = await _db.RoomMembers.Where(m => m.RoomId == room.Id && m.UserId == userId)
            .Select(m => m.Id).FirstOrDefaultAsync();
        await _hub.Clients.Group(code).SendAsync("MemberFinished", memberId);

        if (wasSwiping && room.Status != RoomStatus.Swiping)
            await _hub.Clients.Group(code).SendAsync("ResultReady");

        return Ok(new { ready = room.Status != RoomStatus.Swiping });
    }

    // STATUS (chine-check 'to ng room.js every 4 seconds bilang backup)
    // GET /Room/Status?code=K7PQ2M -> { status, state }
    [HttpGet]
    public async Task<IActionResult> Status(string code)
    {
        var room = await _db.Rooms.Where(r => r.Code == code)
            .Select(r => new { r.Id, r.Status, r.Round }).FirstOrDefaultAsync();
        if (room == null) return NotFound();
        if (!await IsMemberAsync(room.Id, _users.GetUserId(User)!)) return StatusCode(StatusCodes.Status403Forbidden);

        return Ok(new { status = room.Status.ToString(), state = $"{room.Status}-{room.Round}" });
    }

    // RESULT
    // GET /Room/Result?code=K7PQ2M, match, tie comparison, o no match
    public async Task<IActionResult> Result(string code)
    {
        var room = await _db.Rooms.Include(r => r.MatchedVenue).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();

        var userId = _users.GetUserId(User)!;
        if (!await IsMemberAsync(room.Id, userId)) return RedirectToAction(nameof(Join), new { code });
        if (room.Status is RoomStatus.Lobby or RoomStatus.Swiping) return GoToRoom(room);

        var vm = new ResultViewModel { Room = room, IsHost = room.HostId == userId };

        // TIE
        // yung mga tied place, pinakamalapit una
        if (room.Status is RoomStatus.Tie or RoomStatus.TieEnded)
        {
            var ids = await _match.GetTiedVenueIdsAsync(room.Id, room.Round);
            var venues = await _db.Venues.Where(v => ids.Contains(v.Id)).ToListAsync();
            vm.Tied = venues
                .Select(v => new TiedVenue(v, DeckService.DistanceKm(room.Lat, room.Lng, v.Lat, v.Lng)))
                .OrderBy(t => t.DistanceKm)
                .ToList();
        }

        SetRoomState(room);
        return View(vm);
    }

    // TIE: VOTE AGAIN (host lang)
    // bagong round, yung mga tied place lang yung iswi-swipe ulit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Revote(string code)
    {
        var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();
        if (room.HostId != _users.GetUserId(User)) return Forbid();

        if (room.Status == RoomStatus.Tie)
        {
            room.Round++;
            room.Status = RoomStatus.Swiping;
            room.Members.ForEach(m => m.Finished = false);
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(code).SendAsync("SwipingStarted");
        }
        return GoToRoom(room);
    }

    // NO MATCH: TRY AGAIN (host lang)
    // bagong round, buong deck ulit, parehong mga tao
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TryAgain(string code)
    {
        var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();
        if (room.HostId != _users.GetUserId(User)) return Forbid();

        if (room.Status == RoomStatus.NoMatch)
        {
            room.Round++;
            room.Status = RoomStatus.Swiping;
            room.Members.ForEach(m => m.Finished = false);
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(code).SendAsync("SwipingStarted");
        }
        return GoToRoom(room);
    }

    // TIE: NO MORE VOTING (host lang)
    // tapos na, "kayo na bahala!" na
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EndVoting(string code)
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();
        if (room.HostId != _users.GetUserId(User)) return Forbid();

        if (room.Status == RoomStatus.Tie)
        {
            room.Status = RoomStatus.TieEnded;
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(code).SendAsync("ResultReady");
        }
        return GoToRoom(room);
    }

    // MY ROOMS
    // GET /Room/Mine, lahat ng room na kasali ka, pinakabago una
    public async Task<IActionResult> Mine()
    {
        var userId = _users.GetUserId(User)!;
        var rooms = await _db.Rooms
            .Where(r => r.Members.Any(m => m.UserId == userId))
            .Include(r => r.MatchedVenue)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new MyRoomItem(r, r.Members.Count, r.HostId == userId))
            .ToListAsync();
        return View(rooms);
    }
    // LEAVE (lobby lang)
    // POST /Room/Leave
    // host umalis = burahin yung buong room (cascade sa members), sasabihan yung iba
    // member umalis = tanggalin lang siya sa room
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(string code)
    {
        var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return RedirectToAction(nameof(Create));

        var userId = _users.GetUserId(User)!;

        if (room.HostId == userId)
        {
            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(code).SendAsync("RoomDeleted", "The host left, so the room was closed.");
            TempData["Message"] = "You left, so the room was closed.";
        }
        else if (room.Status == RoomStatus.Lobby)
        {
            var me = room.Members.FirstOrDefault(m => m.UserId == userId);
            if (me != null)
            {
                _db.RoomMembers.Remove(me);
                await _db.SaveChangesAsync();
                // pangalan para masabi sa iba kung sino yung umalis
                var name = (await _users.GetUserAsync(User))?.DisplayName ?? "Someone";
                await _hub.Clients.Group(code).SendAsync("MemberLeft", name);
            }
        }

        return RedirectToAction(nameof(Create));
    }
    // DELETE ROOM (host lang)
    // POST /Room/Delete, tanggal yung room kasama members tsaka votes (cascade)
    // yung mga nasa loob pa, sasabihan para makaalis sila
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == code);
        if (room == null) return NotFound();
        if (room.HostId != _users.GetUserId(User)) return Forbid();

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
        await _hub.Clients.Group(code).SendAsync("RoomDeleted");

        TempData["Message"] = $"Room {code} was deleted.";
        return RedirectToAction(nameof(Mine));
    }

    // HELPERS
    // NOTE: Forbid() sa mga page = "access denied" page
    // sa mga tinatawag ng fetch (vote, finish, status) StatusCode(403) para malinis yung sagot sa javascript

    // member ba 'tong tao sa room?
    private Task<bool> IsMemberAsync(int roomId, string userId) =>
        _db.RoomMembers.AnyAsync(m => m.RoomId == roomId && m.UserId == userId);

    // dadalhin sa tamang page base sa status ng room
    private IActionResult GoToRoom(Room room) => room.Status switch
    {
        RoomStatus.Lobby => RedirectToAction(nameof(Lobby), new { code = room.Code }),
        RoomStatus.Swiping => RedirectToAction(nameof(Swipe), new { code = room.Code }),
        _ => RedirectToAction(nameof(Result), new { code = room.Code })
    };

    // kailangan 'to ng room.js para malaman kung luma na yung page
    private void SetRoomState(Room room)
    {
        ViewBag.Code = room.Code;
        ViewBag.State = $"{room.Status}-{room.Round}";
    }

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
        return string.Create(6, chars, (span, c) =>
        {
            for (int i = 0; i < span.Length; i++) span[i] = c[Random.Shared.Next(c.Length)];
        });
    }
}
