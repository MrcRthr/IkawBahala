# Team guide: who works on what, and how we write code

Read this before you start a task. Most problems in a 4-person repo come from two people editing the same file, or from one person renaming an id that another person's code needs.

---

## 1. Who owns what

Each file has one owner. You can **read** any file. To **change** a file you don't own, ask its owner first (or ask them to do it).

### Member 1: Lead / Backend (Mac)
| Files | What to do |
|---|---|
| `Areas/Identity/` | Register page with a **Display Name** field (rooms show names, not emails) |
| `Controllers/RoomController.cs` | All room actions: Create, Join, Lobby, Start, Swipe, Vote, Finish, Status, Result, Revote, EndVoting |
| `Services/MatchService.cs` | Save votes, decide match / tie / no match (tie rules: `GUIDE-FIXES.md` #17) |
| `Models/`, `Data/ApplicationDbContext.cs`, `Data/Migrations/`, `Program.cs`, `Hubs/RoomHub.cs` | **Only the Lead edits these.** Need a new field? Ask the Lead. |
| Pull requests | Review and merge everyone's PRs into `main` |

### Member 2: Data + Live updates
| Files | What to do |
|---|---|
| `Data/venues.csv`, `docs/venues-template.xlsx` | Venue data (fix the duplicate Sikhab row, add more places) |
| `wwwroot/images/venues/` | Photos for every place (JPG, about 800px wide), then fill the `ImageUrl` column |
| `wwwroot/js/room.js` | SignalR live updates: member joined, swiping started, result ready, plus the 4-second backup check |

### Member 3: Frontend, Rooms
| Files | What to do |
|---|---|
| `Views/Room/Create.cshtml`, `Join.cshtml`, `Lobby.cshtml` | Create room form, join form, lobby (member list, invite link, Start button for host) |
| `Views/Room/Swipe.cshtml`, `Result.cshtml` | Group swiping page, result page (match, tie comparison, no match) |
| `Views/Shared/_SwipeCard.cshtml`, `wwwroot/js/swipe.js` | The swipe card and swipe behavior |
| `wwwroot/css/site.css`, **ROOM section only** | Room styles |

### Member 4: Frontend, Solo + Layout
| Files | What to do |
|---|---|
| `Views/Shared/_Layout.cshtml`, `_LoginPartial.cshtml` | Navbar, footer, overall page frame |
| `Views/Home/Index.cshtml` | Home page |
| `Views/Solo/Index.cshtml`, `_PlaceCard.cshtml` | Solo mode design (whoever already started styling solo takes this role) |
| Identity pages (login / register) | **Styling only**, after the Lead finishes the Register logic |
| `wwwroot/css/site.css`, **`:root` + LAYOUT, HOME, SOLO sections** | Design colors/fonts (everyone uses these), plus their own sections |
| `wwwroot/images/placeholder.svg` | Optional: swap for a designed "no photo" image |

### Shared file: `site.css`
Two people edit it, so it's split into labeled sections. **Only edit your own section.** Add new rules at the bottom of your section, never in someone else's.

```css
/* DESIGN COLORS AND FONTS */   <- Member 4
/* LAYOUT */                    <- Member 4
/* HOME */                      <- Member 4
/* SOLO LIST */                 <- Member 4
/* SWIPE CARD */                <- Member 3
/* ROOM */                      <- Member 3
```

---

## 2. Order of work

```
Lead:      Register (display name) -> Create/Join/Lobby/Start -> Vote/Finish/Status -> Result/Revote/EndVoting
Member 2:  photos + data fixes ----> room.js (test once Lobby/Start work) -------------------> help test
Member 3:  Create/Join/Lobby pages -> Swipe page -> Result + tie comparison page ----------> polish
Member 4:  :root colors + layout --> home + solo design -> login/register styling ---------> polish
```

- Members 3 and 4 can start **today**; the pages exist already, they just need content and style.
- Member 2 can start photos **today**; `room.js` can be written now but only tested once the Lead's Lobby/Start work.
- Do the `:root` colors and fonts **first** (Member 4), so Member 3 can use the same variables.

---

## 3. Contracts: names you must NOT rename

Pages, JavaScript and the controller find each other by these names. Restyle and rearrange freely, but keep these exactly. Each file also lists them in a `KEEP` comment at the top.

| File | Must keep | Used by |
|---|---|---|
| `Views/Solo/Index.cshtml` | ids `filters`, `lat`, `lng`, `location-status`, `pick`, `picked`; form field names `Category`, `MaxPriceTier`, `Lat`, `Lng` | the page's own script, `SoloController` |
| `Views/Solo/_PlaceCard.cshtml` | class `place-card`, `data-name` | random pick |
| `Views/Shared/_SwipeCard.cshtml` | class `swipe-card`, `data-id`, `data-name`, `hidden`, `draggable="false"` on the img | `swipe.js` |
| `Views/Room/Swipe.cshtml` | ids `deck`, `like`, `pass`, `waiting`, `revote-banner` | `swipe.js`, `room.js` |
| `Views/Room/Lobby.cshtml` | ids `members`, `member-count` | `room.js` |
| `Views/Room/Result.cshtml` | id `compare`, class `badge-best` | tie comparison |
| Lobby / Swipe / Result | `const ROOM_CODE` and `const ROOM_STATE` set **before** `room.js` loads | `room.js` |

**Controller endpoints the JavaScript calls** (Lead builds these, Members 2 and 3 call them):

| Call | Sends | Returns |
|---|---|---|
| `POST /Room/Vote` | JSON `{ code, venueId, liked }` | match info (Lead decides the shape, tells Member 3) |
| `POST /Room/Finish?code=...` | nothing | whether the result is ready |
| `GET /Room/Status?code=...` | nothing | `{ status, state }`, e.g. `{ "status": "Swiping", "state": "Swiping-1" }` |

**SignalR messages** (sent by the controller through `RoomHub`, received by `room.js`): `MemberJoined`, `SwipingStarted`, `ResultReady`. Don't rename them on one side only.

If you really need to rename one of these, tell the person on the other side **in the same PR**.

---

## 4. Code style

### Comments (all files)
- Casual **Taglish**.
- `//` only, in C#, JavaScript and Razor `@{ }` blocks. **CSS can't use `//`**: use `/* */` there, or the rules below it break.
- **CAPS** for a section label, lowercase for the details under it.
- `TASK:` = the main job in that file, `TODO` = a step still missing. Delete a TODO once it's done.
- Don't write member names or step numbers in comments.

```csharp
// JOIN ROOM
// bawal pag puno na yung room o tapos na yung swiping
```

### C#
```csharp
namespace IkawBahala.Controllers;           // file-scoped namespace (with semicolon)

public class RoomController : Controller    // PascalCase: classes, methods, properties
{
    private readonly MatchService _match;   // _camelCase: private fields

    public async Task<IActionResult> Lobby(string code)   // async method -> await inside
    {
        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Code == code);   // camelCase: local variables
        if (room == null) return NotFound();
        return View(room);
    }
}
```
- Every form `POST` gets `[HttpPost, ValidateAntiForgeryToken]`.
- Use `await` with every database call (`ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`). Never `.Result` or `.Wait()`.
- Database work goes in controllers and services, **never in views**.
- Use `RedirectToAction(nameof(Lobby), new { code })` instead of typing URLs.

### Razor views (`.cshtml`)
```cshtml
@model Room
@{
    // LOBBY
    // KEEP itong mga id: members, member-count
    ViewData["Title"] = "Lobby";
}

<a asp-action="Join" asp-route-code="@Model.Code">Invite link</a>
<form asp-action="Start" method="post"> ... </form>
```
- `@model` on line 1.
- Comments go inside `@{ }` with `//`, like the example. Don't use `<!-- -->` (it's sent to the browser) or `@* *@`.
- A `<form asp-action="..." method="post">` adds the anti-forgery token for you.
- Use tag helpers (`asp-action`, `asp-controller`, `asp-for`, `asp-route-...`), not hard-coded `href="/Room/..."`.
- Partial views start with `_` (`_PlaceCard.cshtml`).
- **Never** use `Html.Raw(...)` on anything a user typed (names, room codes): it allows HTML injection.

### JavaScript
```js
const list = document.getElementById('members');   // const by default, let only if it changes, never var
const li = document.createElement('li');
li.textContent = name;                              // textContent, NEVER innerHTML with names
list.append(li);

document.getElementById('like')?.addEventListener('click', () => vote(true));   // addEventListener, not onclick="" in HTML
```
- camelCase names, single quotes, semicolons.
- Plain JavaScript; don't add jQuery code or new libraries without asking the Lead.
- Use `?.` when an element may not exist on every page.
- With `fetch`, check `if (!res.ok) return;` before `res.json()`.

### CSS
```css
/* SOLO LIST */
/* yung grid ng places */
.place-card {
  border-radius: var(--radius);   /* use the :root variables, not new hex colors */
  color: var(--text);
}
```
- Class names in kebab-case: `place-card`, `revote-banner`.
- Colors, fonts and radius come from the `:root` variables. Need a new color? Member 4 adds it to `:root`.
- Design for **phones first** (the demo is on phones). Test with DevTools phone view (Ctrl+Shift+M in Chrome).
- Bootstrap classes (`btn`, `d-flex`, `mt-3`, ...) are allowed.

### Formatting
The repo has an `.editorconfig` file. Visual Studio and VS Code read it automatically, so everyone gets the same indentation (4 spaces; 2 for CSS) and line endings. **Don't reformat whole files** you didn't change: format-on-save tools that rewrite every line make PRs unreadable and cause merge conflicts. Only format the lines you touched.

---

## 5. Git routine

**Never commit directly to `main`.** One branch per task.

```bash
# start a task
git checkout main
git pull
git checkout -b feature/<short-task-name>     # e.g. feature/lobby-page, feature/room-js

# while working: commit small, push often
git add .
git commit -m "Add invite link to lobby"     # short, English, starts with a verb
git push -u origin feature/<short-task-name>

# every morning: get the others' work
git fetch origin
git merge origin/main
```

Then open a **pull request** on GitHub into `main`. The Lead reviews and merges.

**Before you push, check:**
- [ ] `dotnet build` has 0 errors
- [ ] the page you changed works in the browser (phone view too)
- [ ] you only changed files you own (`git status` shows them)
- [ ] no `KEEP` ids were renamed
- [ ] no `bin/`, `obj/`, passwords or connection strings in the commit

**After pulling, if the app crashes on venues or categories:** `dotnet ef database drop`, then `dotnet watch`.

**Merge conflict?** VS Code highlights it. Keep both sides when they're in different sections; if it's in a file you don't own, take theirs and ask the owner. Stuck: push your branch and ask the Lead. Don't delete the folder and reclone.
