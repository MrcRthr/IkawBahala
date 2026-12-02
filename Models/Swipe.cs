namespace IkawBahala.Models;

// SWIPE
// isang vote: ni-like (o ni-pass) ng taong 'to yung place na 'to, sa room na 'to, sa round na 'to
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
