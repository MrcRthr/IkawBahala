namespace IkawBahala.Models;

// SWIPE
// one vote: this person liked (or passed on) this place, in this room, in this round
public class Swipe
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;
    public int VenueId { get; set; }
    public Venue Venue { get; set; } = null!;
    public int Round { get; set; } = 1;
    public bool Liked { get; set; }
}
