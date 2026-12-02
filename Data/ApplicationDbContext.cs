using IkawBahala.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IkawBahala.Data;

// CODE-FIRST
// these classes + the setup below basically ARE our database design
// wanna change a table? edit it here or in Models/, then make a new migration: dotnet ef migrations add <Name>
// never change tables by hand in ssms
public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // TABLES
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomMember> RoomMembers => Set<RoomMember>();
    public DbSet<Swipe> Swipes => Set<Swipe>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // this one makes the login tables (AspNetUsers and friends)
        base.OnModelCreating(b);

        // VENUES
        b.Entity<Venue>(e =>
        {
            // saves "Cafe" instead of 0 so it's readable in ssms
            e.Property(v => v.Category).HasConversion<string>().HasMaxLength(20);
        });

        // ROOMS
        b.Entity<Room>(e =>
        {
            // no two rooms with the same code
            e.HasIndex(r => r.Code).IsUnique();
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(r => r.Category).HasConversion<string>().HasMaxLength(20);
            // restrict = can't delete a user or venue that a room still points to
            e.HasOne(r => r.Host).WithMany()
             .HasForeignKey(r => r.HostId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.MatchedVenue).WithMany()
             .HasForeignKey(r => r.MatchedVenueId).OnDelete(DeleteBehavior.Restrict);
        });

        // ROOM MEMBERS
        b.Entity<RoomMember>(e =>
        {
            // you can't join the same room twice
            e.HasIndex(m => new { m.RoomId, m.UserId }).IsUnique();
            // delete a room and its members go with it
            e.HasOne(m => m.Room).WithMany(r => r.Members)
             .HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.User).WithMany()
             .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        // SWIPES
        b.Entity<Swipe>(e =>
        {
            // one vote per person, per place, per round
            e.HasIndex(s => new { s.RoomId, s.UserId, s.VenueId, s.Round }).IsUnique();
            // delete a room and its swipes go with it
            e.HasOne(s => s.Room).WithMany(r => r.Swipes)
             .HasForeignKey(s => s.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.User).WithMany()
             .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Venue).WithMany()
             .HasForeignKey(s => s.VenueId).OnDelete(DeleteBehavior.Restrict);
        });

        // heads up: if everything was cascade, sql server would reject it ("multiple cascade paths")
    }
}
