// SWIPE
// TASK: make the cards swipeable with the buttons and by dragging
// shows one .swipe-card at a time, with like/pass buttons and drag to swipe
// solo mode and rooms both use this
// HOOKS the page can set:
// window.onVote(venueId, liked) -> rooms only, runs after every swipe
// window.onDeckEnd(likedCards) -> runs when the last card is gone

document.addEventListener('DOMContentLoaded', () => {
    const cards = [...document.querySelectorAll('.swipe-card')];
    const liked = [];
    let index = 0;

    // SHOW CURRENT CARD
    function showCurrent() {
        // TODO
        // only show cards[index]
        // once index >= cards.length, hide #like and #pass and call window.onDeckEnd?.(liked)
    }

    // VOTE
    function vote(like) {
        // TODO
        // add the 'swipe-right' or 'swipe-left' class, remember the likes, index++
        // call window.onVote?.(card.dataset.id, like), then setTimeout(showCurrent, 300)
    }

    // BUTTONS
    // TODO
    // #like -> vote(true), #pass -> vote(false)

    // DRAG
    // TODO
    // pointerdown / pointermove / pointerup on each card, dragging past 100px counts as a vote

    showCurrent();
});
