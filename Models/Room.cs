using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// ROOM
// isang group session: yung host, yung filters niya, yung mga nag-join, tsaka yung mga vote
public class Room
{
    public int Id { get; set; }

    // 6 na letters/numbers, parang K7PQ2M
    [Required, StringLength(6)] public string Code { get; set; } = "";

    [Required] public string HostId { get; set; } = "";
    public AppUser Host { get; set; } = null!;

    public RoomStatus Status { get; set; } = RoomStatus.Lobby;

    // round 1 yung unang swipe, 2 pataas pag tie revote na
    public int Round { get; set; } = 1;

    // ilang tao ang pwedeng pumasok (kasama na yung host)
    [Range(2, 10)] public int MaxMembers { get; set; } = 4;

    // FILTERS
    // pag null yung category, kahit anong category pwede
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
