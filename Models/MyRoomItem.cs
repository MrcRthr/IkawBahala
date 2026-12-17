namespace IkawBahala.Models;

// MY ROOMS ROW
// isang room sa "My rooms" list, kasama kung ilan na yung members tsaka kung ikaw yung host
public record MyRoomItem(Room Room, int MemberCount, bool IsHost);
