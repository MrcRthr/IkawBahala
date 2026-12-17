# Rubric checklist

Where each Part 1 item lives in the app, and how to show it during the demo.
Part 2 (documentation) is ours to write. Use this as a map, not as text to copy.

## 1. MVC, OOP and SOLID (15)
| What to show | Where |
|---|---|
| Models / Views / Controllers split | `Models/`, `Views/`, `Controllers/` |
| Business logic outside controllers | `Services/DeckService.cs`, `MatchService.cs`, `VenueService.cs` |
| Interfaces + dependency injection (Dependency Inversion) | `Services/I*.cs`, registered in `Program.cs` ("OUR SERVICES") |
| Single Responsibility | deck = filtering/shuffle, match = voting rules, venue = CRUD |
| Inheritance / extending a framework class (Open/Closed) | `AppUser : IdentityUser`, `AppUserManager : UserManager<AppUser>` (overrides `DeleteAsync`) |
| Encapsulation | `Venue.PhotoUrl` / `WebpageUrl` computed properties, private helpers in services |
| Enums + extension method | `Models/Enums.cs` (`Category.DisplayName()`) |

## 2. CRUD with EF Core + SQL Server, async (20)
| Operation | Venues (admin) | Rooms | Accounts |
|---|---|---|---|
| Create | Manage places → Add place | Create room | Register |
| Read | list + search + category filter, Details | My rooms, Lobby, Result | Profile |
| Update | Edit | join, votes, revote | change display name |
| Delete | Delete (confirm page, warns about rooms) | host deletes room | Delete personal data |

- Code-first: `Data/ApplicationDbContext.cs` + `Data/Migrations/`
- Every database call is `async` / `await` (`ToListAsync`, `SaveChangesAsync`, ...)
- Validation: data annotations on `Models/Venue.cs`, shown on the form; duplicate names blocked
- Relationships: Room → Members / Swipes (cascade), Venue / User links (restrict, cleaned up before delete)

## 3. Functionality and usability (15)
Demo flow: register → solo mode → create room → open the invite link in a second browser (incognito) → start → swipe → match / tie → revote. Then log in as admin → Manage places → add, edit, delete.
- Success messages after save/delete (TempData), error messages on forms
- Works on phone (try the browser's device toolbar)

## 4. Unit tests: NUnit (10)
`IkawBahala.Tests/`: 37 tests, Arrange / Act / Assert, in-memory DB.
Open `IkawBahala.sln` → Test Explorer → Run All (all green).
Covers: distance + shuffle, deck filters, match rules (unanimous, most likes, tie, no match, revote), venue CRUD, controller results, validation, account delete cleanup.

## 5. GitHub + UI (10)
- Public repo, feature branches + pull requests (see Insights → Network on GitHub)
- Bootstrap grid, forms, tables, alerts, badges; Figma theme in `wwwroot/css/site.css`

## Before submitting
- [ ] Everyone pulls `main`, runs it once, and runs the tests
- [ ] Screenshots for the documentation (each CRUD page, a room on two browsers, Test Explorer all green)
- [ ] Documentation written in our own words
