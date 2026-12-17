// LIVE ROOM UPDATES
// kumokonekta sa room tapos nagre-react sa mga live message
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
// may bagong pumasok sa lobby, idagdag sa list tapos i-update yung "3 / 5 joined"
connection.on('MemberJoined', name => {
    const list = document.getElementById('members');
    if (!list) return;
    const li = document.createElement('li');
    // textContent, hindi innerHTML, para di ma-inject ng html yung pangalan
    li.textContent = name;
    list.append(li);
    const count = document.getElementById('member-count');
    if (count) count.textContent = list.children.length;
});

// nag-start yung swiping (o nag-revote yung host)
connection.on('SwipingStarted', () => go('Swiping'));

// may result na: match, no match, tie, o tapos na yung tie
connection.on('ResultReady', () => go('Result'));

// binura ng host yung room, balik sa My rooms
const roomGone = () => {
    // toast sa My rooms page (kapalit ng lumang alert box)
    ikbToastNext('The host deleted this room.', 'error');
    location.href = '/Room/Mine';
};
connection.on('RoomDeleted', roomGone);

// START
// sumali sa group ng room, ulitin pag nag-reconnect kasi nawawala yung groups
const joinGroup = () => connection.invoke('JoinRoomGroup', ROOM_CODE);
connection.onreconnected(joinGroup);
connection.start().then(joinGroup).catch(() => {
    // di makakonekta (hal. mahina signal), yung backup check sa baba na lang ang bahala
});

// BACKUP CHECK
// pag may na-miss na live message, iba na yung state ng room kaysa sa page na 'to
const backup = setInterval(async () => {
    try {
        const res = await fetch(`/Room/Status?code=${encodeURIComponent(ROOM_CODE)}`);
        // wala na yung room (na-miss yung live message)
        if (res.status === 404) { clearInterval(backup); roomGone(); return; }
        if (!res.ok) return;
        const { status, state } = await res.json();
        if (state !== ROOM_STATE) go(status);
    } catch {
        // walang internet saglit, subukan ulit mamaya
    }
}, 4000);
