namespace IkawBahala.Models;

// ROOM MEMBER
// yung taong nag-join sa room (kasama dito yung host)
public class RoomMember
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    // magiging true pag naubos na niya yung deck ngayong round
    public bool Finished { get; set; }
}
