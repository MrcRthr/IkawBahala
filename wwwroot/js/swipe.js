// SWIPE
// TASK: gawing swipeable yung mga card, gamit yung buttons tsaka pag-drag
// isa-isang pinapakita yung .swipe-card, may like/pass buttons tsaka drag to swipe
// gamit 'to ng solo mode tsaka rooms
// HOOKS na pwedeng i-set ng page:
// window.onVote(venueId, liked) -> rooms lang, tumatakbo pagkatapos ng bawat swipe
// window.onDeckEnd(likedCards) -> tumatakbo pag ubos na yung huling card

document.addEventListener('DOMContentLoaded', () => {
    const cards = [...document.querySelectorAll('.swipe-card')];
    const liked = [];
    let index = 0;

    // SHOW CURRENT CARD
    function showCurrent() {
        // TODO
        // cards[index] lang ang ipakita
        // pag index >= cards.length na, itago #like tsaka #pass tapos tawagin window.onDeckEnd?.(liked)
    }

    // VOTE
    function vote(like) {
        // TODO
        // idagdag yung 'swipe-right' o 'swipe-left' class, tandaan yung likes, index++
        // tawagin window.onVote?.(card.dataset.id, like), tapos setTimeout(showCurrent, 300)
    }

    // BUTTONS
    // TODO
    // #like -> vote(true), #pass -> vote(false)

    // DRAG
    // TODO
    // pointerdown / pointermove / pointerup sa bawat card, pag lumagpas ng 100px yung drag, vote na 'yon

    showCurrent();
});
