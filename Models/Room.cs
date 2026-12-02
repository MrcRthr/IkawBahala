using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// ROOM
// one group session: a host, their filters, the people who joined, and the votes
public class Room
{
    public int Id { get; set; }

    // 6 letters/numbers like K7PQ2M
    [Required, StringLength(6)] public string Code { get; set; } = "";

    [Required] public string HostId { get; set; } = "";
    public AppUser Host { get; set; } = null!;

    public RoomStatus Status { get; set; } = RoomStatus.Lobby;

    // round 1 is the first swipe, 2+ means it's a tie revote
    public int Round { get; set; } = 1;

    // how many people the host lets in (host included)
    [Range(2, 10)] public int MaxMembers { get; set; } = 4;

    // FILTERS
    // null category means any category
    public Category? Category { get; set; }
    [Range(1, 3)] public int MaxPriceTier { get; set; } = 3;
    public double RadiusKm { get; set; } = 5;
    public double Lat { get; set; }
    public double Lng { get; set; }

    // RESULT
    public int? MatchedVenueId { get; set; }
    public Venue? MatchedVenue { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<RoomMember> Members { get; set; } = new();
    public List<Swipe> Swipes { get; set; } = new();
}
