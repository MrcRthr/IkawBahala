using Microsoft.AspNetCore.SignalR;

namespace IkawBahala.Hubs;

// OWNER: lead (step 8.2)
// LIVE UPDATES
// the server sends these to everyone in a room:
// "MemberJoined" (with the display name), "SwipingStarted", "ResultReady"
public class RoomHub : Hub
{
    // JOIN GROUP
    // each browser joins a group named after the room code (room.js calls this)
    public Task JoinRoomGroup(string code) => Groups.AddToGroupAsync(Context.ConnectionId, code);
}
