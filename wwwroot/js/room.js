// LIVE ROOM UPDATES
// TASK: i-connect sa room tapos mag-react sa mga live message
// gamit 'to ng lobby, swipe tsaka result pages
// kailangan i-set muna ng page yung ROOM_CODE tsaka ROOM_STATE (parang "Swiping-1") bago i-load 'tong file

// GO TO PAGE
// dadalhin ka sa tamang page base sa status ng room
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
// 'MemberJoined' -> magdagdag ng <li> sa #members (textContent gamitin) tapos i-update #member-count
// 'SwipingStarted' -> go('Swiping')
// 'ResultReady' -> go('Result')

// START
// TODO
// i-start yung connection, tapos i-invoke 'JoinRoomGroup' gamit ROOM_CODE
// ulitin pag nag-reconnect, kasi nawawala yung groups pag nag-reconnect

// BACKUP CHECK
// TODO
// every 4 seconds i-fetch /Room/Status, tapos kung state !== ROOM_STATE, go(status)
