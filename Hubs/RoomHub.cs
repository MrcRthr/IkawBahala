using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace IkawBahala.Hubs;

// LIVE UPDATES
// ito yung sine-send ng server sa lahat ng nasa room:
// "MemberJoined" (kasama display name), "SwipingStarted", "ResultReady"
// naka-login lang pwede kumonekta, kapareho ng rooms
[Authorize]
public class RoomHub : Hub
{
    // JOIN GROUP
    // bawat browser sumasali sa group na pangalan ay room code (tinatawag 'to ng room.js)
    public Task JoinRoomGroup(string code) => Groups.AddToGroupAsync(Context.ConnectionId, code);
}
