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

// PROFILE BUBBLE
// pareho 'to ng Models/Avatar.cs (initials tsaka kulay)
function avatar(name) {
    const parts = (name || '?').split(' ').filter(Boolean);
    const initials = parts.length > 1 ? parts[0][0] + parts[parts.length - 1][0] : (parts[0] || '?')[0];
    let sum = 0;
    for (let i = 0; i < (name || '').length; i++) sum += name.charCodeAt(i);
    const color = sum % 6;
    const span = document.createElement('span');
    span.className = `avatar avatar-c${color}`;
    span.textContent = initials.toUpperCase();
    return span;
}

// MESSAGES
// may bagong pumasok sa lobby: ilagay yung profile niya sa unang bakanteng slot, tapos i-update yung "3 / 5 joined"
connection.on('MemberJoined', name => {
    const list = document.getElementById('members');
    if (!list) return;
    const li = document.createElement('li');
    li.className = 'member member-new';
    const label = document.createElement('span');
    label.className = 'member-name';
    // textContent, hindi innerHTML, para di ma-inject ng html yung pangalan
    label.textContent = name;
    li.append(avatar(name), label);
    const slot = list.querySelector('.member-empty');
    slot ? slot.replaceWith(li) : list.append(li);
    const count = document.getElementById('member-count');
    if (count) count.textContent = list.querySelectorAll('.member:not(.member-empty)').length;
});

// tapos na yung isang tao sa swipe: i-check yung profile niya sa waiting screen
connection.on('MemberFinished', id => {
    document.querySelector(`.person[data-member="${id}"]`)?.classList.add('person-done');
    window.onMemberFinished?.();
});

// nag-start yung swiping (o nag-revote yung host)
connection.on('SwipingStarted', () => go('Swiping'));

// may result na: match, no match, tie, o tapos na yung tie
connection.on('ResultReady', () => go('Result'));

// nawala yung room: binura ng host, o nag-expire (walang nag-join sa loob ng 5 minutes)
// toast sa susunod na page (kapalit ng lumang alert box)
// pag ikaw mismo yung pumindot ng Leave (na-confirm na), huwag nang pansinin yung messages ng room
// kasi aalis ka na rin, baka ma-reload pa yung lobby tapos ma-join ka ulit
const leaving = () => !!document.querySelector('.lobby-leave[data-confirmed]');

const roomGone = (message = 'This room is no longer available.') => {
    if (leaving()) return;
    ikbToastNext(message, 'error');
    location.href = '/Room/Mine';
};
// may kasamang message pag umalis yung host sa lobby (Leave), wala pag dinelete sa My rooms
connection.on('RoomDeleted', message => roomGone(message || 'The host deleted this room.'));

// MAY UMALIS SA LOBBY
// i-reload yung lobby para tama ulit yung listahan, bilang, tsaka countdown (pag mag-isa na ulit)
connection.on('MemberLeft', name => {
    if (!document.getElementById('members') || leaving()) return;
    ikbToastNext(`${name || 'Someone'} left the room.`, 'info');
    location.reload();
});
const EXPIRED_MSG = 'Room closed: nobody joined within 5 minutes.';
connection.on('RoomExpired', () => roomGone(EXPIRED_MSG));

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
        // kung nandiyan pa yung countdown, ibig sabihin nag-expire siya kasi walang sumali
        if (res.status === 404) {
            clearInterval(backup);
            roomGone(document.getElementById('room-timer') ? EXPIRED_MSG : undefined);
            return;
        }
        if (!res.ok) return;
        const { status, state } = await res.json();
        if (state !== ROOM_STATE) go(status);
    } catch {
        // walang internet saglit, subukan ulit mamaya
    }
}, 4000);
