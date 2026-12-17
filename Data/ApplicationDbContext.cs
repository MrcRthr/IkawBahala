using IkawBahala.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// CODE-FIRST
// itong mga class tsaka yung setup sa baba, ito na mismo yung database design natin
// gusto mo baguhin yung table? dito o sa Models/ mo i-edit, tapos gawa ng bagong migration: dotnet ef migrations add <Name>
// wag na wag mag-edit ng tables mano-mano sa ssms
public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // TABLES
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomMember> RoomMembers => Set<RoomMember>();
    public DbSet<Swipe> Swipes => Set<Swipe>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ito yung gumagawa ng login tables (AspNetUsers at iba pa)
        base.OnModelCreating(b);

        // VENUES
        b.Entity<Venue>(e =>
        {
            // "Cafe" yung nase-save imbes na 0, para readable sa ssms
            e.Property(v => v.Category).HasConversion<string>().HasMaxLength(20);
        });

        // ROOMS
        b.Entity<Room>(e =>
        {
            // bawal magkapareho yung code ng dalawang room
            e.HasIndex(r => r.Code).IsUnique();
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(r => r.Category).HasConversion<string>().HasMaxLength(20);
            // restrict = di pwede i-delete yung user o venue kung may room pang naka-turo dito
            e.HasOne(r => r.Host).WithMany()
             .HasForeignKey(r => r.HostId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.MatchedVenue).WithMany()
             .HasForeignKey(r => r.MatchedVenueId).OnDelete(DeleteBehavior.Restrict);
        });

        // ROOM MEMBERS
        b.Entity<RoomMember>(e =>
        {
            // di ka pwedeng mag-join ng dalawang beses sa iisang room
            e.HasIndex(m => new { m.RoomId, m.UserId }).IsUnique();
            // pag na-delete yung room, kasama nang mabubura yung members nito
            e.HasOne(m => m.Room).WithMany(r => r.Members)
             .HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.User).WithMany()
             .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        // SWIPES
        b.Entity<Swipe>(e =>
        {
            // isang vote lang bawat tao, bawat place, bawat round
            e.HasIndex(s => new { s.RoomId, s.UserId, s.VenueId, s.Round }).IsUnique();
            // pag na-delete yung room, kasama nang mabubura yung swipes nito
            e.HasOne(s => s.Room).WithMany(r => r.Swipes)
             .HasForeignKey(s => s.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.User).WithMany()
             .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Venue).WithMany()
             .HasForeignKey(s => s.VenueId).OnDelete(DeleteBehavior.Restrict);
        });

        // heads up: pag cascade lahat, ire-reject ng sql server ("multiple cascade paths")
    }
}
