# Ikaw Bahala

A group decision app: friends swipe on nearby places, and the app finds the one everyone likes.
ASP.NET Core MVC (.NET 10) · EF Core code-first · SQL Server · SignalR · Razor + vanilla JS.

- **Build guide:** `docs/Ikaw Bahala – Step-by-Step Build Guide.pdf`
- **Fixes & changes to the guide (these win when the two disagree):** `docs/GUIDE-FIXES.md`
- **Team guide (who owns which files, code style, git routine): `docs/TEAM.md`. Read this first.**

## What works now
Everything runs end to end:
- **Accounts:** register with a display name, log in/out, a profile page to change your name, and deleting your own account (your rooms and votes are cleaned up first).
- **Solo mode:** filter by category and budget, nearest places first.
- **Group rooms:** create, invite link, join, live lobby, start, swipe, unanimous match, most-likes winner, tie comparison with vote again / no more voting, no match. Live updates use SignalR, with a 4-second backup check if a phone loses the connection.
- **My rooms:** every room you're in; the host can delete a room (people still inside are sent out).
- **Manage places (admin only):** full CRUD for venues with search, category filter, validation and a delete confirmation.

| Done | Still to do |
|---|---|
| Everything above, 58 real places, 37 NUnit tests | Venue photos, real Webpage links in the data |

**After pulling new code:** just run `dotnet watch`. On every start the app applies new migrations. If `Data/venues.csv` changed since the last start, it syncs the Venues table with it (adds new places, updates changed ones, removes ones no longer in the file). No database drop needed.

> If the CSV is unchanged, the sync is skipped, so edits made in **Manage places** stay. If the CSV *does* change, the CSV wins: put permanent changes in the CSV.

### Admin account
Created automatically on first start from the `Admin` section of `appsettings.json`:

| Email | Password |
|---|---|
| `admin@ikawbahala.com` | `Admin123` |

Log in with it and **Manage places** appears in the menu. This is a demo account for class; change the password in `appsettings.json` (or user-secrets) for anything real.

### Tests
NUnit project in `IkawBahala.Tests/` (37 tests, Arrange–Act–Assert, in-memory database, so SQL Server isn't needed).
- **Visual Studio:** open `IkawBahala.sln`, then **Test → Test Explorer → Run All**.
- **Terminal:** `dotnet test IkawBahala.sln`

## Setup

### Windows (Members 2–4)

**1. Install these once**
| Tool | Where | Check it worked |
|---|---|---|
| .NET 10 SDK | dotnet.microsoft.com/download/dotnet/10.0 | `dotnet --version` starts with 10 |
| SQL Server Express **LocalDB** | SQL Server Express installer → *Download Media* → **LocalDB** | `sqllocaldb info` lists `MSSQLLocalDB` |
| Git for Windows | git-scm.com | `git --version` |
| VS Code + **C# Dev Kit** extension | code.visualstudio.com | — |
| SSMS or the **SQL Server (mssql)** VS Code extension (optional, only for looking at the database) | | — |

**2. Accept the GitHub invite.** Check your email, or go to github.com/MrcRthr/IkawBahala.

**3. Set up Git, the EF tool and HTTPS (once, in a new terminal)**
```bash
git config --global user.name "Your GitHub username"
git config --global user.email "your-github-email@example.com"
dotnet tool install --global dotnet-ef --version 10.*
dotnet dev-certs https --trust
```
Close and reopen the terminal after installing `dotnet-ef` so Windows finds it. Click **Yes** when the certificate prompt appears.

**4. Clone and run**
```bash
git clone https://github.com/MrcRthr/IkawBahala.git
cd IkawBahala
dotnet restore
dotnet ef database update
dotnet watch
```
The site opens in your browser. Don't change `appsettings.json`: its LocalDB connection already works on Windows.

**5. Find your tasks.** Search the project for `TODO` (Ctrl+Shift+F), or install the **Todo Tree** extension. Each file's header says `OWNER: ...`.

**6. Every task, every time**
```bash
git checkout main
git pull
dotnet ef database update          # only matters if the Lead pushed a new migration
git checkout -b feature/<task-name>
# ...work, save, test...
git add .
git commit -m "Short description"
git push -u origin feature/<task-name>
```
Then open a pull request on GitHub. Someone reviews it, then it gets merged.

**If something breaks**
| Problem | Fix |
|---|---|
| `dotnet ef` not found | Reopen the terminal; if it still fails, add `%USERPROFILE%\.dotnet\tools` to PATH |
| "Cannot open database" / LocalDB error | `sqllocaldb start MSSQLLocalDB`, then try again |
| "Invalid object name 'Venues'" | The Lead hasn't pushed the first migration yet. Pull again later |
| Browser says the site isn't secure | `dotnet dev-certs https --trust`, then restart `dotnet watch` |
| Every file shows as changed | Run `git config --global core.autocrlf false`, then reclone |
| Build suddenly shows lots of Razor errors (RZ1021, "Markup in a code block…") in views that worked before | The background compiler got stuck: `dotnet build-server shutdown`, then build again |
| Places look old or missing after pulling | Make sure you pulled `main` and restarted the app: the venues sync from `Data/venues.csv` whenever the file changed (look for "Venues synced" in the terminal) |
| Tests don't show in Test Explorer | Open `IkawBahala.sln` (not the folder), build once, then click Run All |

**Mac (Lead):** SQL Server runs in Docker, with the connection string in user-secrets (see `docs/GUIDE-FIXES.md` #2–3).

The SignalR browser script downloads automatically into `wwwroot/lib/microsoft/signalr/` on build (`libman.json`).

## Folder map
```
IkawBahala.sln  open this in Visual Studio (app + tests)
Controllers/   HomeController, SoloController, RoomController, VenuesController (admin CRUD)
Models/        AppUser, Venue, Room, RoomMember, Swipe, AppSetting, Enums, view models, SwipeDto
Data/          ApplicationDbContext, DbSeeder, venues.csv, Migrations/ (Lead only)
Services/      interfaces (IDeckService, IMatchService, IVenueService) + their classes,
               AppUserManager (safe account delete)
IkawBahala.Tests/  NUnit tests
Hubs/          RoomHub (SignalR)
Views/         Home, Solo, Room, Shared (_Layout, _SwipeCard, _LoginPartial)
wwwroot/       css/site.css, js/swipe.js, js/room.js, images/venues/
docs/          build guide + GUIDE-FIXES
```

## Team rules (short version)
- Never push to `main`. Use one branch per task and merge through a pull request.
- Only edit files you own (see `docs/TEAM.md`). Never rename a `KEEP` id.
- **Only the Lead creates migrations.** Run `dotnet ef database update` after pulling one.
- Code-first: never create or change tables in SSMS.
- Never commit passwords, `bin/` or `obj/`.
