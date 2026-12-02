using IkawBahala.Data;
using IkawBahala.Hubs;
using IkawBahala.Models;
using IkawBahala.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DATABASE
// sa windows, yung localdb string sa appsettings.json ang gamit
// sa mac naman, naka-override 'to gamit dotnet user-secrets (nasa README kung paano)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ACCOUNTS
// walang email confirmation kasi wala naman tayong pang-send ng email
// tsaka mas simple yung password rules para madali mag-test
builder.Services.AddDefaultIdentity<AppUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// OUR SERVICES
builder.Services.AddScoped<DeckService>();
builder.Services.AddScoped<MatchService>();
builder.Services.AddSignalR();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// SEEDING
// tuwing magsi-start yung app, tinatakbo nito yung migrations tapos nilo-load yung Data/venues.csv
await DbSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// LIVE ROOM UPDATES
app.MapHub<RoomHub>("/roomHub");

app.Run();
