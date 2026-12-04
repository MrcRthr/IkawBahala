// SWIPE
// isa-isang pinapakita yung .swipe-card, may like/pass buttons tsaka drag to swipe
// gamit 'to ng rooms (wala nang swiping sa solo)
// HOOKS na pwedeng i-set ng page:
// window.onVote(venueId, liked) -> rooms lang, tumatakbo pagkatapos ng bawat swipe
// window.onDeckEnd(likedCards) -> tumatakbo pag ubos na yung huling card

document.addEventListener('DOMContentLoaded', () => {
    const cards = [...document.querySelectorAll('.swipe-card')];
    const liked = [];
    let index = 0;

    // habang umaandar yung animation, bawal muna mag-vote ulit (iwas double vote)
    let busy = false;

    // SHOW CURRENT CARD
    function showCurrent() {
        cards.forEach((c, i) => c.hidden = i !== index);

        // ubos na? itago yung buttons tapos sabihan yung page
        if (index >= cards.length) {
            document.getElementById('like')?.setAttribute('hidden', '');
            document.getElementById('pass')?.setAttribute('hidden', '');
            window.onDeckEnd?.(liked);
        }
    }

    // VOTE
    function vote(like) {
        const card = cards[index];
        if (!card || busy) return;
        busy = true;

        card.classList.add(like ? 'swipe-right' : 'swipe-left');
        if (like) liked.push(card);
        index++;
        window.onVote?.(card.dataset.id, like);

        // hintayin matapos yung animation bago ipakita yung susunod
        setTimeout(() => { busy = false; showCurrent(); }, 300);
    }

    // BUTTONS
    document.getElementById('like')?.addEventListener('click', () => vote(true));
    document.getElementById('pass')?.addEventListener('click', () => vote(false));

    // DRAG
    // gumagana sa mouse tsaka touch, pag lumagpas ng 100px yung drag, vote na 'yon
    cards.forEach(card => {
        let dragging = false, startX = 0, dx = 0;

        card.addEventListener('pointerdown', e => {
            if (busy) return;
            dragging = true;
            startX = e.clientX;
            dx = 0;
            card.setPointerCapture(e.pointerId);
            // walang transition habang hinihila para sumunod agad sa daliri
            card.style.transition = 'none';
        });

        card.addEventListener('pointermove', e => {
            if (!dragging) return;
            dx = e.clientX - startX;
            card.style.transform = `translateX(${dx}px) rotate(${dx / 15}deg)`;
        });

        card.addEventListener('pointerup', () => {
            if (!dragging) return;
            dragging = false;
            card.style.transition = '';
            // lagpas 100px = vote, kung hindi, balik sa gitna
            if (Math.abs(dx) > 100) vote(dx > 0);
            else card.style.transform = '';
            dx = 0;
        });

        // na-cancel yung drag (hal. may notification), ibalik lang sa gitna
        card.addEventListener('pointercancel', () => {
            dragging = false;
            dx = 0;
            card.style.transition = '';
            card.style.transform = '';
        });
    });

    showCurrent();
});
