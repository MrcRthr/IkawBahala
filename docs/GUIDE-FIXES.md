# Ikaw Bahala – Fixes to the Build Guide

These fixes go with *Ikaw Bahala – Step-by-Step Build Guide.pdf*. Wherever a fix below covers something in the guide, use the fix. Once the repo exists, move this file to `docs/`.

**Changes from the guide**
- **.NET 10** instead of .NET 8.
- **3 members** instead of 4. The new roles are in the *Team* section at the end.
- **The Lead develops on a Mac** and creates the repo. **Members 2 and 3 develop on Windows** and clone it.

| # | Step | Problem | Severity |
|---|------|---------|----------|
| 1 | 0 | Tool versions must all be 10.x (the latest dotnet-ef and SignalR client are already 11) | Blocks setup |
| 2 | 0 | Windows members need .NET 10 + LocalDB; the Lead's Mac needs SQL Server in Docker | Blocks setup |
| 3 | 1, Rules | The Lead's Docker database password would end up in Git | Security |
| 4 | 1 | Mac and Windows save line endings differently, so every file shows as changed | Merge noise |
| 5 | 2.6 | The switch from `IdentityUser` to `AppUser` is easy to miss | Crash |
| 6 | 5.4 | Default Lat/Lng in the hidden inputs may be ignored | Wrong results |
| 7 | 6.1 | `/Solo/Deck` opened directly (refresh or back button) gives a 405 error | Error page |
| 8 | 6.3 | If no places match, swipe.js still runs and crashes | JS error |
| 9 | 6.3 | The "try again" link for an empty shortlist was never written | Missing feature |
| 10 | 6.3 | Shortlist uses `innerHTML` with place names | XSS |
| 11 | 8.6 | `Vote` / `Finish` don't check room membership, so outsiders can vote | Security/logic |
| 12 | 8.4 | Random tie-break: two members finishing at once can get different winners | Replaced by #17 |
| 13 | 8.8 | A member who misses the SignalR message is stuck on "Waiting…" | Demo risk |
| 17 | 2, 8 | **New feature:** a tie shows a comparison, then the host chooses Revote or No more voting | Feature change |
| 18 | 2, 3 | **EF Core code-first** made explicit: real foreign keys, relationships, delete rules, readable enum columns, no manual SQL edits | Project requirement |
| 19 | 7 | **New feature:** the host sets the group size (2–10); the room refuses joins once it's full | Feature change |
| 20 | 7.1 | `Join(string? code)` (GET) and `Join(string code)` (POST) have the same C# signature, so the guide's code doesn't compile (CS0111) | Build error |
| 21 | 6 | **Change:** solo mode is a nearest-first list of places (no swiping); replaces #7–10 | Feature change |
| 14 | 8.8 | Failed `fetch` (403/404) throws an error in the browser | JS error |
| 15 | 9.3 | `/images/placeholder.jpg` is used but never created | Broken image |
| 16 | 9.3 | Dragging a card on desktop drags the image instead | Swipe broken on desktop |

---

## 1. Tool versions (Steps 0, 3.2, 4.2, 8.1)

Everything must be **10.x**. The commands without a version would now install 11.x.

| Tool / package | Command |
|---|---|
| .NET SDK | 10.0.100 or newer (`dotnet --list-sdks`) |
| EF Core CLI | `dotnet tool install --global dotnet-ef --version 10.*` |
| Identity scaffolder (Step 4.2, Lead only) | `dotnet tool install -g dotnet-aspnet-codegenerator --version 10.*` |
| Scaffolder package (Step 4.2) | `dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design --version 10.*` |
| LibMan CLI (Step 8.1) | `dotnet tool install -g Microsoft.Web.LibraryManager.Cli` |
| SignalR browser client (Step 8.1) | `libman install @microsoft/signalr@10.0.11 -p unpkg -d wwwroot/lib/microsoft/signalr --files dist/browser/signalr.min.js` |
| CsvHelper (Step 3.2) | `dotnet add package CsvHelper` (latest is fine) |

Before running `dotnet new`, the Lead puts this `global.json` in the repo root and commits it, so everyone builds with the same SDK:
```json
{ "sdk": { "version": "10.0.100", "rollForward": "latestFeature" } }
```

## 2. Step 0 for each machine

**Members 2 & 3 (Windows)**
1. .NET 10 SDK from dotnet.microsoft.com/download/dotnet/10.0, then check with `dotnet --version` (should start with 10).
2. VS Code + the **C# Dev Kit** extension.
3. Git (Git for Windows), and a GitHub account.
4. **SQL Server Express with LocalDB.** In the installer, choose *Download Media → LocalDB*, or choose the Custom install and tick LocalDB. Check it with `sqllocaldb info` (it should list `MSSQLLocalDB`).
5. SSMS or the **SQL Server (mssql)** VS Code extension.
6. `dotnet tool install --global dotnet-ef --version 10.*`

These members use the connection string in `appsettings.json` exactly as committed. They don't need to set anything up.

**Lead (Mac, Apple Silicon)**
1. .NET 10 SDK (already installed), VS Code + C# Dev Kit, Git, Docker Desktop.
2. Docker Desktop → Settings → General → turn on **"Use Rosetta for x86_64/amd64 emulation"**.
3. Start SQL Server. Choose your own strong password: 8+ characters, with upper, lower, digit and symbol.
```bash
docker run -d --name ikawbahala-sql --platform linux/amd64 \
  -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong!Pass1>" \
  -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```
   Each day after that: `docker start ikawbahala-sql`.
4. `dotnet tool install --global dotnet-ef --version 10.*`

## 3. Keep the Lead's password out of Git (Step 1, Rule 6)

`appsettings.json` keeps the **LocalDB** connection string, which has no password, for the Windows members. On the Mac, the Lead overrides it with user-secrets, which are stored outside the repo:

```bash
dotnet user-secrets init        # skip if the .csproj already has <UserSecretsId>
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=IkawBahala;User Id=sa;Password=<YourStrong!Pass1>;TrustServerCertificate=True;MultipleActiveResultSets=true"
```
In Development, ASP.NET Core loads user-secrets automatically, and so does `dotnet ef`. Both machines use the SQL Server provider, so the migrations the Lead creates work on LocalDB unchanged.

## 4. Line endings (Step 1)

Before the first commit, the Lead adds a `.gitattributes` file to the repo root:
```
* text=auto eol=lf
*.cmd text eol=crlf
*.bat text eol=crlf
*.png binary
*.jpg binary
*.xlsx binary
```
Without it, Windows (CRLF) and Mac (LF) line endings make every file look changed and cause constant merge conflicts.

## 5. IdentityUser → AppUser checklist (Step 2.6)

After this step, the following search must return **zero** results:
```bash
grep -rn "IdentityUser\b" --include=*.cs --include=*.cshtml . | grep -v Migrations
```
Places to change: `Program.cs` (`AddDefaultIdentity<AppUser>`) and `Views/Shared/_LoginPartial.cshtml` (`SignInManager<AppUser>`, `UserManager<AppUser>`, plus `@using IkawBahala.Models`).

## 6. Default location (Step 5.1 / 5.4)

`asp-for` writes the model's value (0) into the input, which can override the hand-written `value=`. Put the defaults in the model instead:

```csharp
public double Lat { get; set; } = 14.5986;   // PUP Sta. Mesa, used if location is blocked
public double Lng { get; set; } = 121.0108;
```
```html
<input type="hidden" asp-for="Lat" id="lat" />
<input type="hidden" asp-for="Lng" id="lng" />
```

## 7. GET /Solo/Deck (Step 6.1)

> **Replaced by #21.** Solo mode no longer has a deck page.

Add this to `SoloController`:
```csharp
[HttpGet]
public IActionResult Deck() => RedirectToAction(nameof(Index));
```

## 8–10. Solo deck page (Step 6.3): replaces the guide's `Views/Solo/Deck.cshtml`

> **Replaced by #21.** Solo mode no longer swipes. Rooms still use `swipe.js`.

```cshtml
@model List<Venue>

@if (!Model.Any())
{
    <p>No places match your filters. Try a bigger distance or a higher price.</p>
    <a asp-action="Index">Change filters</a>
}
else
{
    <div id="deck">
        @foreach (var v in Model) { <partial name="_SwipeCard" model="v" /> }
    </div>
    <button id="pass">Pass</button> <button id="like">Like</button>

    <div id="shortlist" hidden>
        <h2>Your shortlist</h2>
        <ul id="liked-list"></ul>
        <p id="empty-shortlist" hidden>You didn't like any place.</p>
        <button id="pick">Ikaw Bahala!</button>
        <p id="picked"></p>
        <a asp-action="Index">Try again</a>
    </div>

    @section Scripts {
        <script src="~/js/swipe.js"></script>
        <script>
            window.onDeckEnd = (likedCards) => {
                document.getElementById('deck').hidden = true;
                document.getElementById('shortlist').hidden = false;
                const list = document.getElementById('liked-list');
                likedCards.forEach(c => {
                    const li = document.createElement('li');
                    li.textContent = c.dataset.name;          // textContent: no HTML injection
                    list.append(li);
                });
                if (!likedCards.length) {
                    document.getElementById('empty-shortlist').hidden = false;
                    document.getElementById('pick').hidden = true;
                    return;
                }
                document.getElementById('pick').onclick = () => {
                    const c = likedCards[Math.floor(Math.random() * likedCards.length)];
                    document.getElementById('picked').textContent = `Punta tayo sa ${c.dataset.name}!`;
                };
            };
        </script>
    }
}
```
The `Scripts` section now sits inside `else`, so swipe.js only loads when there are cards (fixes #8).

## 11. Only room members can vote (Step 8.6)

Add this helper to `RoomController` and use it in `Vote` and `Finish`:
```csharp
private Task<bool> IsMemberAsync(int roomId, string userId) =>
    _db.RoomMembers.AnyAsync(m => m.RoomId == roomId && m.UserId == userId);
```
```csharp
// in Vote, after the room null-check:
var userId = _users.GetUserId(User)!;
if (!await IsMemberAsync(room.Id, userId)) return Forbid();
var matched = await _match.RecordSwipeAsync(room, userId, dto.VenueId, dto.Liked);

// in Finish, after the room null-check:
var userId = _users.GetUserId(User)!;
if (!await IsMemberAsync(room.Id, userId)) return Forbid();
await _match.FinishAsync(room, userId);
```

## 12. Random tie-break: removed

There's no random pick anymore. A tie now goes to the comparison screen (see #17). Two `Finish` requests running at once both reach the same tied list, so the race condition is gone.

## 13. Fallback if a SignalR message is missed (Step 8.6 / 8.7)

The fallback compares the room's **state** (`status-round`, e.g. `Swiping-2`) with the state the page was loaded in. If they differ, the page moves to the right screen. This covers the lobby, the waiting screen and the tie screen.

`Lobby`, `Swipe` and `Result` each set two values before returning the view:
```csharp
ViewBag.Code  = code;
ViewBag.State = $"{room.Status}-{room.Round}";
```
and each of those views defines them for the script:
```html
<script>const ROOM_CODE = '@ViewBag.Code'; const ROOM_STATE = '@ViewBag.State';</script>
```

Add a status check to `RoomController`:
```csharp
// ---------- STATUS (polled as a fallback) ----------
[HttpGet]
public async Task<IActionResult> Status(string code)
{
    var room = await _db.Rooms.Where(r => r.Code == code)
                              .Select(r => new { r.Status, r.Round }).FirstOrDefaultAsync();
    if (room == null) return NotFound();
    return Ok(new { status = room.Status.ToString(), state = $"{room.Status}-{room.Round}" });
}
```

`wwwroot/js/room.js`: replaces the guide's version (Step 8.7):
```js
// Needs ROOM_CODE and ROOM_STATE from the page.
const go = status => location.href =
    status === 'Lobby'   ? `/Room/Lobby?code=${ROOM_CODE}` :
    status === 'Swiping' ? `/Room/Swipe?code=${ROOM_CODE}` :
                           `/Room/Result?code=${ROOM_CODE}`;

const connection = new signalR.HubConnectionBuilder()
    .withUrl('/roomHub')
    .withAutomaticReconnect()
    .build();

connection.on('MemberJoined', name => {
    const list = document.getElementById('members');
    if (!list) return;
    const li = document.createElement('li');
    li.textContent = name;                    // textContent, not innerHTML: blocks script injection
    list.append(li);
    const count = document.getElementById('member-count');
    if (count) count.textContent = list.children.length;   // "3 / 5 joined"
});
connection.on('SwipingStarted', () => go('Swiping'));   // also used for a revote
connection.on('ResultReady',    () => go('Result'));    // match, no match, tie, or tie ended

const joinGroup = () => connection.invoke('JoinRoomGroup', ROOM_CODE);
connection.onreconnected(joinGroup);      // groups are lost on reconnect, so rejoin
connection.start().then(joinGroup);

// Fallback: if a live message was missed, the room's state no longer matches this page
setInterval(async () => {
    const res = await fetch(`/Room/Status?code=${ROOM_CODE}`);
    if (!res.ok) return;
    const { status, state } = await res.json();
    if (state !== ROOM_STATE) go(status);
}, 4000);
```
Load `signalr.min.js` and `room.js` on the **Result** page too, so non-hosts on the tie screen follow the host's choice.

## 14. Handle failed requests (Step 8.8)

In `Views/Room/Swipe.cshtml`, add `if (!res.ok) return;` right after each `await fetch(...)` in `onVote` and `onDeckEnd`, before calling `res.json()`.

## 15. Placeholder image (Step 9.3)

Done: `wwwroot/images/placeholder.svg` ("No photo yet"), used by both card partials. Replace it with a designed one later if you want. Also create the `wwwroot/images/venues/` folder for venue photos (Step 3.1).

## 16. Desktop drag (Step 9.3 / 9.5)

In `_SwipeCard.cshtml`:
```html
<img src="@img" alt="@Model.Name" draggable="false" />
```
In `site.css`:
```css
.swipe-card img { pointer-events: none; }
```

## 17. New feature: tie → comparison → revote or end

**New match rules (replaces the guide's Step 8 "Match rules"):**
1. Each swipe is saved once per round.
2. After a Like, count that venue's likes **in this round**. If likes = number of members, it's a **match**.
3. When a member reaches the end of the deck, they're marked Finished.
4. When all members are Finished and there's no match:
   - **one** venue has the most likes → that venue wins (**Matched**)
   - **two or more** venues tie for the most likes → **Tie**
   - zero likes in round 1 → **No match**
5. On **Tie**, everyone sees the tied venues compared by **distance** (from the room's location) and **price**. **The host** chooses:
   - **Vote again:** a new round where everyone swipes only on the tied venues, under the same rules. Another tie shows the comparison again. If nobody likes anything in a revote, the previous tie stays.
   - **No more voting:** the room ends as **TieEnded**. The comparison stays on screen with "Kayo na bahala!" Choosing a place from there is up to the group, outside the app.

```
Swiping ──all finished──► one top venue ──► Matched
   ▲                      several tied ──► Tie ──host: No more voting──► TieEnded
   │                      zero likes   ──► NoMatch      │
   └──────────── host: Vote again (Round + 1) ◄─────────┘
```

### 17.1 Models (Step 2)

The tie feature needs `Room.Round`, `Swipe.Round` and the `Tie` / `TieEnded` statuses. These are already in the final entity classes in **section 18**, so take the models from there.

New `Models/ResultViewModel.cs`:
```csharp
namespace IkawBahala.Models;

public record TiedVenue(Venue Venue, double DistanceKm);

public class ResultViewModel
{
    public Room Room { get; set; } = null!;
    public List<TiedVenue> Tied { get; set; } = new();
    public bool IsHost { get; set; }
}
```

### 17.2 `Services/DeckService.cs`: move the shuffle into its own method

Revotes reuse the shuffle. Replace the shuffle loop in `GetDeckAsync` with `Shuffle(venues, seed);` and add:
```csharp
public static void Shuffle<T>(List<T> list, int seed)
{
    var rng = new Random(seed);
    for (int i = list.Count - 1; i > 0; i--)
    {
        int j = rng.Next(i + 1);
        (list[i], list[j]) = (list[j], list[i]);
    }
}
```

### 17.3 `Services/MatchService.cs`: replaces the guide's version (Step 8.4)
```csharp
using IkawBahala.Data;
using IkawBahala.Models;
using Microsoft.EntityFrameworkCore;
namespace IkawBahala.Services;

public class MatchService
{
    private readonly ApplicationDbContext _db;
    public MatchService(ApplicationDbContext db) => _db = db;

    // Saves one swipe for the current round. Returns the venue Id if this swipe made a unanimous match.
    public async Task<int?> RecordSwipeAsync(Room room, string userId, int venueId, bool liked)
    {
        if (room.Status != RoomStatus.Swiping) return room.MatchedVenueId;

        bool exists = await _db.Swipes.AnyAsync(s => s.RoomId == room.Id && s.Round == room.Round
                                                  && s.UserId == userId && s.VenueId == venueId);
        if (!exists)
        {
            _db.Swipes.Add(new Swipe { RoomId = room.Id, Round = room.Round, UserId = userId,
                                       VenueId = venueId, Liked = liked });
            await _db.SaveChangesAsync();
        }
        if (!liked) return null;

        int members = await _db.RoomMembers.CountAsync(m => m.RoomId == room.Id);
        int likes = await _db.Swipes.CountAsync(s => s.RoomId == room.Id && s.Round == room.Round
                                                 && s.VenueId == venueId && s.Liked);
        if (likes < members) return null;

        room.Status = RoomStatus.Matched;
        room.MatchedVenueId = venueId;
        await _db.SaveChangesAsync();
        return venueId;
    }

    // Marks a member done. When everyone is done: one top venue = Matched, several = Tie, none = NoMatch.
    public async Task FinishAsync(Room room, string userId)
    {
        var member = await _db.RoomMembers.FirstOrDefaultAsync(m => m.RoomId == room.Id && m.UserId == userId);
        if (member == null) return;
        member.Finished = true;
        await _db.SaveChangesAsync();

        if (room.Status != RoomStatus.Swiping) return;
        bool allDone = await _db.RoomMembers.Where(m => m.RoomId == room.Id).AllAsync(m => m.Finished);
        if (!allDone) return;

        var top = await GetTiedVenueIdsAsync(room.Id, room.Round);
        if (top.Count == 0)
            room.Status = RoomStatus.NoMatch;                 // only possible in round 1
        else if (top.Count == 1)
        {
            room.Status = RoomStatus.Matched;
            room.MatchedVenueId = top[0];
        }
        else
            room.Status = RoomStatus.Tie;
        await _db.SaveChangesAsync();
    }

    // The venues with the most likes in this round.
    // If nobody liked anything in a revote, the previous round's tie stands.
    public async Task<List<int>> GetTiedVenueIdsAsync(int roomId, int round)
    {
        for (int r = round; r >= 1; r--)
        {
            var tally = await _db.Swipes
                .Where(s => s.RoomId == roomId && s.Round == r && s.Liked)
                .GroupBy(s => s.VenueId)
                .Select(g => new { VenueId = g.Key, Likes = g.Count() })
                .ToListAsync();
            if (tally.Count == 0) continue;
            int top = tally.Max(t => t.Likes);
            return tally.Where(t => t.Likes == top).Select(t => t.VenueId).OrderBy(id => id).ToList();
        }
        return new();
    }
}
```

### 17.4 `RoomController` changes (Step 8.6)

**Swipe:** a revote deck holds only the tied venues, and the "already swiped" list only counts this round. Replace the deck and `done` lines with:
```csharp
List<Venue> deck;
if (room.Round == 1)
    deck = await _deck.GetDeckAsync(filters, room.Id);         // seed = room Id -> same order for all
else
{
    var tiedIds = await _match.GetTiedVenueIdsAsync(room.Id, room.Round - 1);
    deck = await _db.Venues.Where(v => tiedIds.Contains(v.Id)).OrderBy(v => v.Id).ToListAsync();
    DeckService.Shuffle(deck, room.Id * 31 + room.Round);
}

var done = await _db.Swipes.Where(s => s.RoomId == room.Id && s.Round == room.Round && s.UserId == userId)
                           .Select(s => s.VenueId).ToListAsync();
ViewBag.Code  = code;
ViewBag.State = $"{room.Status}-{room.Round}";
ViewBag.Round = room.Round;
return View(deck.Where(v => !done.Contains(v.Id)).ToList());
```

**Result:** replaces the guide's version:
```csharp
// ---------- RESULT ----------
public async Task<IActionResult> Result(string code)
{
    var room = await _db.Rooms.Include(r => r.MatchedVenue).FirstOrDefaultAsync(r => r.Code == code);
    if (room == null) return NotFound();
    var userId = _users.GetUserId(User)!;
    if (!await IsMemberAsync(room.Id, userId)) return Forbid();
    if (room.Status == RoomStatus.Lobby)   return RedirectToAction(nameof(Lobby), new { code });
    if (room.Status == RoomStatus.Swiping) return RedirectToAction(nameof(Swipe), new { code });

    var vm = new ResultViewModel { Room = room, IsHost = room.HostId == userId };
    if (room.Status is RoomStatus.Tie or RoomStatus.TieEnded)
    {
        var ids = await _match.GetTiedVenueIdsAsync(room.Id, room.Round);
        var venues = await _db.Venues.Where(v => ids.Contains(v.Id)).ToListAsync();
        vm.Tied = venues
            .Select(v => new TiedVenue(v, DeckService.DistanceKm(room.Lat, room.Lng, v.Lat, v.Lng)))
            .OrderBy(t => t.DistanceKm)
            .ToList();
    }
    ViewBag.Code  = code;
    ViewBag.State = $"{room.Status}-{room.Round}";
    return View(vm);
}
```

**Revote and EndVoting:** new, host only:
```csharp
// ---------- TIE: VOTE AGAIN (host only) ----------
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
    return RedirectToAction(nameof(Swipe), new { code });
}

// ---------- TIE: NO MORE VOTING (host only) ----------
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
    return RedirectToAction(nameof(Result), new { code });
}
```
`Finish` needs no change: `ready` is already true for any status other than `Swiping`, and that includes `Tie`.

### 17.5 `Views/Room/Swipe.cshtml`: revote banner

Add this above the deck:
```cshtml
@if ((int)ViewBag.Round > 1)
{
    <p class="revote-banner">Tie-breaker round @ViewBag.Round: swipe again on the tied places.</p>
}
```

### 17.6 `Views/Room/Result.cshtml`: replaces the guide's version (Step 8.9)
```cshtml
@model ResultViewModel
@{ var room = Model.Room; }

@if (room.Status == RoomStatus.Matched && room.MatchedVenue != null)
{
    var v = room.MatchedVenue;
    <h1>It's a match!</h1>
    <h2>@v.Name</h2>
    <p>@v.Address</p>
    <a href="https://www.google.com/maps/search/?api=1&query=@v.Lat,@v.Lng" target="_blank">Open in Google Maps</a>
}
else if ((room.Status == RoomStatus.Tie || room.Status == RoomStatus.TieEnded) && Model.Tied.Any())
{
    var minKm = Model.Tied.Min(t => t.DistanceKm);
    var minPrice = Model.Tied.Min(t => t.Venue.PriceTier);

    <h1>It's a tie!</h1>
    <p>These places got the same number of likes. Compare them:</p>

    <table id="compare">
        <thead><tr><th>Place</th><th>Distance</th><th>Price</th><th></th></tr></thead>
        <tbody>
        @foreach (var t in Model.Tied)
        {
            <tr>
                <td>@t.Venue.Name<br /><small>@t.Venue.Address</small></td>
                <td>
                    @t.DistanceKm.ToString("0.0") km
                    @if (t.DistanceKm == minKm) { <span class="badge-best">Nearest</span> }
                </td>
                <td>
                    @(new string('₱', t.Venue.PriceTier))
                    @if (t.Venue.PriceTier == minPrice) { <span class="badge-best">Cheapest</span> }
                </td>
                <td><a href="https://www.google.com/maps/search/?api=1&query=@t.Venue.Lat,@t.Venue.Lng" target="_blank">Map</a></td>
            </tr>
        }
        </tbody>
    </table>

    @if (room.Status == RoomStatus.TieEnded)
    {
        <h2>Kayo na bahala!</h2>
        <p>Voting is over. Pick one of these places together.</p>
    }
    else if (Model.IsHost)
    {
        <form asp-action="Revote" method="post">
            <input type="hidden" name="code" value="@room.Code" />
            <button>Vote again (only these places)</button>
        </form>
        <form asp-action="EndVoting" method="post">
            <input type="hidden" name="code" value="@room.Code" />
            <button>No more voting, we'll decide</button>
        </form>
    }
    else
    {
        <p>Waiting for the host to choose: vote again or stop here…</p>
    }
}
else
{
    <h1>No match</h1>
    <p>Walang nagkasundo. Try a new room with wider filters.</p>
}

<a asp-action="Create">New room</a>

@section Scripts {
    <script src="~/lib/microsoft/signalr/dist/browser/signalr.min.js"></script>
    <script>const ROOM_CODE = '@ViewBag.Code'; const ROOM_STATE = '@ViewBag.State';</script>
    <script src="~/js/room.js"></script>
}
```
Keep the ids `compare` and `revote-banner` and the class `badge-best` when restyling.

## 18. Entity Framework Core, code-first (Steps 2–3)

### 18.1 What this means for us
**Entity Framework Core (EF Core)** is our **ORM** (object-relational mapper). We work with C# objects (`Room`, `Venue`, `Swipe`…) and LINQ, and EF Core turns that into SQL for SQL Server. Nobody writes `CREATE TABLE`, `INSERT` or `SELECT` by hand.

**Code-first** means the **C# classes are the source of truth** and the database is generated from them:

```
 C# entity classes  ──►  ApplicationDbContext  ──►  dotnet ef migrations add  ──►  dotnet ef database update  ──►  SQL Server tables
 (Models/*.cs)           (DbSet + Fluent API)        (C# migration file)              (runs the migration)
```

| | Code-first (**ours**) | Database-first (not used) |
|---|---|---|
| Source of truth | C# classes in `Models/` | Tables designed in SSMS |
| How the schema changes | Edit a class → new migration | Edit the table → re-scaffold the classes |
| Schema history | Migration files in Git | None |
| Command we **never** use | — | `dotnet ef dbcontext scaffold` |

**Code-first rules for the team**
1. **Never create or change tables in SSMS.** SSMS is only for *looking* at data.
2. To change the schema: the Lead edits the entity class or `OnModelCreating`, then runs `dotnet ef migrations add <WhatChanged>` (e.g. `AddRoomMaxMembers`), reviews the generated file, and commits it.
3. Everyone else runs `dotnet ef database update` after pulling. The app also applies migrations on startup through `DbSeeder` → `MigrateAsync()`.
4. Never edit or delete a migration that has already been pushed. Fix mistakes with a new migration.
5. Data goes in through code too: the venues come from `DbSeeder`, which reads `venues.csv`.

**Where the ORM is used in our code (useful when presenting to your professor)**

| ORM feature | Where |
|---|---|
| Entity classes, `DbSet<T>` | `Models/*.cs`, `ApplicationDbContext` |
| Data annotations (`[Required]`, `[StringLength]`, `[Range]`) | `Venue`, `Room` |
| Fluent API: keys, relationships, delete rules, unique indexes, value conversions | `ApplicationDbContext.OnModelCreating` (18.3) |
| Migrations | `Data/Migrations/` |
| LINQ queries translated to SQL | `DeckService` (filters), `MatchService` (`GroupBy` vote tally) |
| Eager loading | `Include(r => r.Members).ThenInclude(m => m.User)` in `RoomController` |
| Change tracking + `SaveChangesAsync` | every insert/update (join, swipe, finish, revote) |
| Code-based seeding | `DbSeeder` |

### 18.2 Final entity classes (replace the guide's Steps 2.1–2.4)

`Models/Enums.cs`
```csharp
namespace IkawBahala.Models;

public enum Category { FastFood, StudyHub, Cafe, Activity }
public enum RoomStatus { Lobby, Swiping, Matched, NoMatch, Tie, TieEnded }
```

`Models/AppUser.cs`: unchanged from the guide.

`Models/Venue.cs`
```csharp
using System.ComponentModel.DataAnnotations;
namespace IkawBahala.Models;

public class Venue
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public Category Category { get; set; }
    [Range(1, 3)] public int PriceTier { get; set; }           // 1 = ₱, 2 = ₱₱, 3 = ₱₱₱
    public double Lat { get; set; }
    public double Lng { get; set; }
    [StringLength(200)] public string Address { get; set; } = "";
    [StringLength(300)] public string? ImageUrl { get; set; }
}
```

`Models/Room.cs`
```csharp
using System.ComponentModel.DataAnnotations;
namespace IkawBahala.Models;

public class Room
{
    public int Id { get; set; }
    [Required, StringLength(6)] public string Code { get; set; } = "";   // e.g. K7PQ2M

    [Required] public string HostId { get; set; } = "";
    public AppUser Host { get; set; } = null!;

    public RoomStatus Status { get; set; } = RoomStatus.Lobby;
    public int Round { get; set; } = 1;                        // 1 = first swipe, 2+ = tie revotes
    [Range(2, 10)] public int MaxMembers { get; set; } = 4;    // set by the host, includes the host

    // Filters chosen by the host
    public Category? Category { get; set; }                    // null = any category
    [Range(1, 3)] public int MaxPriceTier { get; set; } = 3;
    public double RadiusKm { get; set; } = 5;
    public double Lat { get; set; }
    public double Lng { get; set; }

    public int? MatchedVenueId { get; set; }
    public Venue? MatchedVenue { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<RoomMember> Members { get; set; } = new();
    public List<Swipe> Swipes { get; set; } = new();
}
```

`Models/RoomMember.cs`
```csharp
namespace IkawBahala.Models;

public class RoomMember
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;
    public bool Finished { get; set; }                         // reached the end of the deck this round
}
```

`Models/Swipe.cs`
```csharp
namespace IkawBahala.Models;

public class Swipe
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;
    public int VenueId { get; set; }
    public Venue Venue { get; set; } = null!;
    public int Round { get; set; } = 1;
    public bool Liked { get; set; }
}
```

### 18.3 `Data/ApplicationDbContext.cs` (replaces the guide's Step 2.5)
```csharp
using IkawBahala.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace IkawBahala.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomMember> RoomMembers => Set<RoomMember>();
    public DbSet<Swipe> Swipes => Set<Swipe>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);   // creates the Identity (AspNet...) tables

        b.Entity<Venue>(e =>
        {
            e.Property(v => v.Category).HasConversion<string>().HasMaxLength(20);   // "Cafe" instead of 0 in SQL
        });

        b.Entity<Room>(e =>
        {
            e.HasIndex(r => r.Code).IsUnique();
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(r => r.Category).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.Host).WithMany()
             .HasForeignKey(r => r.HostId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.MatchedVenue).WithMany()
             .HasForeignKey(r => r.MatchedVenueId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<RoomMember>(e =>
        {
            e.HasIndex(m => new { m.RoomId, m.UserId }).IsUnique();          // can't join twice
            e.HasOne(m => m.Room).WithMany(r => r.Members)
             .HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.User).WithMany()
             .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Swipe>(e =>
        {
            e.HasIndex(s => new { s.RoomId, s.UserId, s.VenueId, s.Round }).IsUnique();   // one vote per round
            e.HasOne(s => s.Room).WithMany(r => r.Swipes)
             .HasForeignKey(s => s.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.User).WithMany()
             .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Venue).WithMany()
             .HasForeignKey(s => s.VenueId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
```
**Why the delete rules matter:** deleting a room automatically deletes its members and swipes (Cascade). Users and venues that are still referenced can't be deleted (Restrict). If everything were Cascade, SQL Server would reject the migration with a *"multiple cascade paths"* error.

### 18.4 Create the database (replaces the guide's Step 2.7)

Delete the template's `Data/Migrations` folder first, then:
```bash
dotnet ef migrations add InitialCreate -o Data/Migrations
dotnet ef database update
```
Open the database in SSMS (read-only) and check for the tables `Venues`, `Rooms`, `RoomMembers`, `Swipes` and `AspNet…`, plus the foreign keys between them. Commit and push.

### 18.5 Reloading venues the code-first way (replaces the guide's Step 3.4 note)

Don't run `DELETE FROM Venues` in SSMS. During development, rebuild the whole database from code instead:
```bash
dotnet ef database drop -f      # deletes the local database (rooms and accounts too; dev only)
dotnet watch                    # startup re-applies all migrations and re-seeds venues.csv
```

## 19. Host sets the group size (Step 7)

**Rules**
- On Create, the host picks a **group size of 2–10, including themselves**. It's stored as `Room.MaxMembers`.
- Joining a full room shows *"This room is full."*
- The lobby shows **"3 / 5 joined"**, updated live.
- The host can tap Start once **at least 2** people have joined, without waiting for the room to fill (so one no-show doesn't block the group).
- A unanimous match still means **everyone who actually joined** liked the place.

### 19.1 `Models/CreateRoomViewModel.cs` (new)
```csharp
using System.ComponentModel.DataAnnotations;
namespace IkawBahala.Models;

public class CreateRoomViewModel : FilterViewModel
{
    [Range(2, 10, ErrorMessage = "Pick 2 to 10 people.")]
    [Display(Name = "Group size (including you)")]
    public int MaxMembers { get; set; } = 4;
}
```

### 19.2 `RoomController` changes

**Create:** use the new view model and save `MaxMembers`:
```csharp
[HttpGet]
public IActionResult Create() => View(new CreateRoomViewModel());

[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Create(CreateRoomViewModel f)
{
    if (!ModelState.IsValid) return View(f);

    string code;
    do { code = NewCode(); } while (await _db.Rooms.AnyAsync(r => r.Code == code));

    var userId = _users.GetUserId(User)!;
    var room = new Room
    {
        Code = code, HostId = userId, MaxMembers = f.MaxMembers, Category = f.Category,
        MaxPriceTier = f.MaxPriceTier, RadiusKm = f.RadiusKm, Lat = f.Lat, Lng = f.Lng
    };
    room.Members.Add(new RoomMember { UserId = userId });     // host is a member too
    _db.Rooms.Add(room);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Lobby), new { code });
}
```

**Join (POST):** replace the `if (!already) { ... }` block with this one. It also handles two people taking the last slot at the same moment:
```csharp
if (!already)
{
    if (room.Members.Count >= room.MaxMembers)
        return JoinError(code, $"This room is full ({room.MaxMembers} people).");

    var member = new RoomMember { UserId = userId };
    room.Members.Add(member);
    await _db.SaveChangesAsync();

    // Two people joined at once for the last slot: the earlier join keeps it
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
}
```

**Start:** require at least 2 members:
```csharp
var room = await _db.Rooms.Include(r => r.Members).FirstOrDefaultAsync(r => r.Code == code);
if (room == null) return NotFound();
if (room.HostId != _users.GetUserId(User)) return Forbid();
if (room.Members.Count < 2)
{
    TempData["Error"] = "Wait for at least 1 more person to join.";
    return RedirectToAction(nameof(Lobby), new { code });
}
// ...rest of Start unchanged
```

### 19.3 Views

`Room/Create.cshtml`: add this to the filter form:
```cshtml
<label asp-for="MaxMembers"></label>
<select asp-for="MaxMembers" asp-items="@(new SelectList(Enumerable.Range(2, 9)))"></select>
<span asp-validation-for="MaxMembers"></span>
```
and change the first line to `@model CreateRoomViewModel`.

`Room/Lobby.cshtml`: add this under the code:
```cshtml
<p><span id="member-count">@Model.Members.Count</span> / @Model.MaxMembers joined</p>
@if (TempData["Error"] != null) { <p class="error">@TempData["Error"]</p> }
```
`room.js` (section 13) already updates `member-count` live. Keep the id `member-count` when restyling.

---

## 20. Join GET and POST can't share a signature (Step 7.1)

Rename the POST method and keep its URL with `[ActionName]`:
```csharp
[HttpPost, ValidateAntiForgeryToken, ActionName("Join")]
public async Task<IActionResult> JoinPost(string code)
{
    // ...same body as the guide's POST Join...
}
```
The form (`<form asp-action="Join" method="post">`) and the URL `/Room/Join` don't change.

## 21. Solo mode is a list, not a swipe deck (Step 6)

Solo mode no longer swipes. `/Solo` is one page:
- **Filters:** category and budget only. Solo has no distance limit; rooms still use `RadiusKm`.
- **List:** every matching place, **nearest first** (from the user's location, or PUP Sta. Mesa if blocked). Each card shows the photo, name, category, price range, distance, description, address, a **Location** button (opens Google Maps) and a **See Menu** button (placeholder, no action yet).
- **Ikaw Bahala!** randomly picks one place from the list and highlights it.

What changed:
- `Venue.Description` (max 500) added with migration `AddVenueDescription`, plus a `Description` column in `Data/venues.csv` and `docs/venues-test.xlsx`.
- `DeckService.GetNearestAsync(f)` for solo; `GetDeckAsync` stays for rooms.
- `SoloController.Index(SoloViewModel)` is a GET form, so refresh and back work. `/Solo/Deck` and `Views/Solo/Deck.cshtml` are gone.
- `Views/Solo/_PlaceCard.cshtml` is the solo card; `_SwipeCard` is rooms only.
- Hidden `Lat`/`Lng` are written with `CultureInfo.InvariantCulture`, because query strings are parsed invariant (a comma-decimal Windows locale would break otherwise).

**Categories** are now `FastFood`, `StudyHub`, `Cafe`, `Activity` (shown as Fast Food, Study Hub, Cafe, Activities). The real data goes in `docs/venues-template.xlsx` (see its Guide sheet), exported as CSV UTF-8 to `Data/venues.csv`.

**If your database was seeded before this change**, the seeder skips it (it only fills an empty table), so descriptions stay blank and old categories (Restaurant, MilkTea, Hangout) crash the app. Reset it once: `dotnet ef database drop`, then `dotnet watch` (it migrates and seeds again).

---

## Team: 3 members (replaces the guide's 4-member table)

> **Outdated: the team now has 4 members.** Roles, file ownership and code style are in `docs/TEAM.md`, which replaces this section.

| Member | Machine | Role | Owns | Steps |
|---|---|---|---|---|
| Member 1 | Mac | Lead / Backend | Repo, `global.json`, `.gitattributes`, code-first entity classes + `ApplicationDbContext` (section 18), **all migrations**, seeder, account setup, RoomController (create/join/lobby/start/vote/finish/status/revote/end voting), MatchService with tie rounds, RoomHub, reviewing pull requests | 1, 2, 3 (seeder), 4 (setup), 7 (controller), 8 (backend) |
| Member 2 | Windows | Data + Solo + Live | Excel venue list + photos, DeckService, solo mode, `room.js` (SignalR client + status fallback) | 3 (data), 5, 6, 8.7 |
| Member 3 | Windows | Frontend | Layout, CSS, `_SwipeCard` + `swipe.js`, login/register styling, every view including the room views (Create, Join, Lobby, Swipe, Result + tie comparison) | 4 (pages), 7.2, 8.8, 8.9, 9 |

**Schedule (2 weeks):**

| Days | Member 1 (Lead) | Member 2 | Member 3 |
|---|---|---|---|
| 1–2 | Repo, models, first migration | Excel venue list | Install tools, study the designs |
| 3–4 | Seeder, accounts | Excel list, DeckService | Layout, swipe card, swipe.js |
| 5–7 | RoomController create/join/lobby/start | Solo mode | Solo + room views (Create, Join, Lobby) |
| 6–9 | MatchService, RoomHub, vote/finish/status | room.js, help test rooms | Swipe + Result views, style every screen |
| **10** | **Feature freeze** | | |
| 11–12 | Phone testing + fixes | Phone testing + fixes | Finish styling, fixes |
| 13–14 | Demo prep | Demo prep | Demo prep |

**First-time clone (Members 2 & 3, Windows), once the Lead has pushed Step 2:**
```bash
git clone https://github.com/<lead-account>/IkawBahala.git
cd IkawBahala
dotnet restore
dotnet ef database update
dotnet watch
```

**Demo with 3 people:** use 3 phones for the room test and the demo, and create a 4th demo account on a laptop browser so the room has more than 3 members. In the Step 10.2 checklist, replace "4 phones" with "3 phones + 1 laptop".

---

### Extra checks for the Step 10.2 test checklist
- [ ] A fresh clone on Windows runs with only `dotnet ef database update` + `dotnet watch`
- [ ] `git status` is clean right after a fresh clone (line endings OK)
- [ ] Opening `/Solo/Deck` directly goes back to the filter form
- [ ] Filters that match nothing show the message with no console errors
- [ ] A logged-in non-member who posts to `/Room/Vote` gets 403
- [ ] With Wi-Fi briefly turned off, the waiting screen still reaches the result
- [ ] Dragging a card with a mouse on desktop works
- [ ] **Tie:** 2 members. A likes only place X and B likes only place Y (1 like each) → after both finish, the comparison screen shows X and Y with distance, price and the Nearest/Cheapest labels
- [ ] Only the host sees "Vote again" and "No more voting"; the others see "Waiting for the host…"
- [ ] Vote again → every phone goes to a deck with only the tied places and a "Tie-breaker round 2" banner
- [ ] Revote where everyone likes the same place → match
- [ ] Revote that ties again → comparison again (round 3 possible)
- [ ] Revote where nobody likes anything → the previous tie's comparison comes back
- [ ] No more voting → every phone shows the comparison with "Kayo na bahala!" and no buttons
- [ ] **Group size:** a host who picks 3 sees "1 / 3 joined"; the count goes up live as people join
- [ ] The 4th person joining a size-3 room sees "This room is full (3 people)."
- [ ] The host alone taps Start → "Wait for at least 1 more person to join."
- [ ] With 2 of 3 joined, the host can still start, and a unanimous match needs only those 2
- [ ] **Code-first:** `dotnet ef database drop -f` then `dotnet watch` rebuilds every table and reloads the venues with no SSMS steps
- [ ] SSMS shows foreign keys `Rooms→AspNetUsers`, `RoomMembers→Rooms`, `Swipes→Rooms/Venues/AspNetUsers`, and readable text in the `Status`/`Category` columns
