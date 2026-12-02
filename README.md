# Ikaw Bahala

A group decision app: friends swipe on nearby places, and the app finds the one everyone likes.
ASP.NET Core MVC (.NET 10) · EF Core code-first · SQL Server · SignalR · Razor + vanilla JS.

- **Build guide:** `docs/Ikaw Bahala – Step-by-Step Build Guide.pdf`
- **Fixes & changes to the guide (these win when the two disagree):** `docs/GUIDE-FIXES.md`

## This is a starter skeleton
The foundation is complete; every feature file is a **stub**. Search the project for `TODO`. Each one names the guide step or GUIDE-FIXES section that explains it, and each file's header names its owner.

| Complete | Stub (you write it) |
|---|---|
| Entity classes (`Models/`), `ApplicationDbContext` (Fluent API), `Program.cs`, Identity settings, `RoomHub`, `.gitattributes`, `global.json`, `libman.json`, `_LoginPartial` (AppUser), nav links | `DbSeeder` CSV loading, `DeckService`, `MatchService`, `SoloController` deck, every `RoomController` action, every view's content, `swipe.js`, `room.js`, CSS design values, real `Data/venues.csv` data |

Not done yet (Lead): the first migration and the Register page display name (Step 4.2–4.3).

## Setup

**Windows (Members 2 & 3):** install the .NET 10 SDK, SQL Server Express **LocalDB**, VS Code + C# Dev Kit, and Git. Then:
```bash
dotnet tool install --global dotnet-ef --version 10.*
git clone <repo-url>
cd IkawBahala
dotnet restore
dotnet ef database update
dotnet watch
```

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
