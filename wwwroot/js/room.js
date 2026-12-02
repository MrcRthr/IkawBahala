// LIVE ROOM UPDATES
// TASK: connect to the room and react to the live messages
// used by the lobby, swipe and result pages
// the page has to set ROOM_CODE and ROOM_STATE (like "Swiping-1") before loading this file

// GO TO PAGE
// sends you to the right page for the room's status
const go = status => location.href =
    status === 'Lobby'   ? `/Room/Lobby?code=${ROOM_CODE}` :
    status === 'Swiping' ? `/Room/Swipe?code=${ROOM_CODE}` :
                           `/Room/Result?code=${ROOM_CODE}`;

// CONNECTION
const connection = new signalR.HubConnectionBuilder()
    .withUrl('/roomHub')
    .withAutomaticReconnect()
    .build();

// MESSAGES
// TODO
// 'MemberJoined' -> add an <li> to #members (use textContent) and update #member-count
// 'SwipingStarted' -> go('Swiping')
// 'ResultReady' -> go('Result')

// START
// TODO
// start the connection, then invoke 'JoinRoomGroup' with ROOM_CODE
// do it again on reconnect, since groups get lost when you reconnect

// BACKUP CHECK
// TODO
// every 4 seconds fetch /Room/Status, and if state !== ROOM_STATE then go(status)
