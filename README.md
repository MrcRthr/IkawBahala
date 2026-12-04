# Ikaw Bahala

A group decision app: friends swipe on nearby places, and the app finds the one everyone likes.
ASP.NET Core MVC (.NET 10) · EF Core code-first · SQL Server · SignalR · Razor + vanilla JS.

- **Build guide:** `docs/Ikaw Bahala – Step-by-Step Build Guide.pdf`
- **Fixes & changes to the guide (these win when the two disagree):** `docs/GUIDE-FIXES.md`

## This is a starter skeleton
The foundation is complete; every feature file is a **stub**. Search the project for `TODO`. Each one names the guide step or GUIDE-FIXES section that explains it, and each file's header names its owner.

| Complete | Stub (you write it) |
|---|---|
| Entity classes (`Models/`), `ApplicationDbContext` (Fluent API), `Program.cs`, Identity settings, `RoomHub`, `.gitattributes`, `global.json`, `libman.json`, `_LoginPartial` (AppUser), nav links | `DbSeeder` CSV loading, `DeckService`, `MatchService`, `SoloController` list, every `RoomController` action, every view's content, `swipe.js`, `room.js`, CSS design values, real `Data/venues.csv` data |

Not done yet (Lead): the first migration and the Register page display name (Step 4.2–4.3).

## Setup

### Windows (Members 2 & 3)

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
| Places have no description, or an error like "Requested value 'Restaurant' was not found" | Your database has old test data: `dotnet ef database drop`, then `dotnet watch` (it rebuilds and reseeds) |

**Mac (Lead):** SQL Server runs in Docker, with the connection string in user-secrets (see `docs/GUIDE-FIXES.md` #2–3).

The SignalR browser script downloads automatically into `wwwroot/lib/microsoft/signalr/` on build (`libman.json`).

## Folder map
```
Controllers/   HomeController, SoloController, RoomController
Models/        AppUser, Venue, Room, RoomMember, Swipe, Enums, view models, SwipeDto
Data/          ApplicationDbContext, DbSeeder, venues.csv, Migrations/ (Lead only)
Services/      DeckService (filters + shuffle), MatchService (match / tie rules)
Hubs/          RoomHub (SignalR)
Views/         Home, Solo, Room, Shared (_Layout, _SwipeCard, _LoginPartial)
wwwroot/       css/site.css, js/swipe.js, js/room.js, images/venues/
docs/          build guide + GUIDE-FIXES
```

## Team rules (short version)
- Never push to `main`. Use one branch per task and merge through a pull request.
- **Only the Lead creates migrations.** Run `dotnet ef database update` after pulling one.
- Code-first: never create or change tables in SSMS.
- Never commit passwords, `bin/` or `obj/`.
