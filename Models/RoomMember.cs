namespace IkawBahala.Models;

// ROOM MEMBER
// someone who joined a room (the host counts too)
public class RoomMember
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    // true once they swiped through the whole deck this round
    public bool Finished { get; set; }
}
