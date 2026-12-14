// SWIPE
// naka-stack yung cards: yung nasa taas yung binobotohan, tapos sumisilip yung susunod na 2 sa likod
// may like/pass buttons tsaka drag to swipe (mouse o daliri)
// gamit 'to ng rooms
// HOOKS na pwedeng i-set ng page:
// window.onVote(venueId, liked) -> tumatakbo pagkatapos ng bawat swipe
// window.onDeckEnd(likedCards) -> tumatakbo pag ubos na yung huling card

document.addEventListener('DOMContentLoaded', () => {
    const cards = [...document.querySelectorAll('.swipe-card')];
    const liked = [];
    let index = 0;

    // ilan yung kita sa stack (yung taas + 2 sa likod)
    const STACK = 3;

    // habang umaandar yung animation, bawal muna mag-vote ulit (iwas double vote)
    let busy = false;

    // STACK LAYOUT
    // data-depth: 0 = nasa taas, 1 tsaka 2 = nasa likod
    // yung lumilipad pa palayo (data-leaving), hayaan munang kita hanggang matapos yung animation
    function layout() {
        cards.forEach((c, i) => {
            const depth = i - index;
            if (depth < 0) {
                // tapos na 'to, wala na sa stack
                delete c.dataset.depth;
                if (!c.dataset.leaving) c.hidden = true;
                return;
            }
            c.hidden = depth >= STACK;
            c.dataset.depth = depth;
            c.style.zIndex = cards.length - i;
        });
    }

    // END OF DECK
    // ubos na? itago yung buttons tapos sabihan yung page
    function checkEnd() {
        if (index < cards.length) return;
        document.getElementById('like')?.setAttribute('hidden', '');
        document.getElementById('pass')?.setAttribute('hidden', '');
        window.onDeckEnd?.(liked);
    }

    // STAMP
    // "LIKE" / "NOPE" na unti-unting lumalabas habang hinihila (0 hanggang 1)
    function stamp(card, dx) {
        card.style.setProperty('--like', Math.max(0, Math.min(1, dx / 100)));
        card.style.setProperty('--nope', Math.max(0, Math.min(1, -dx / 100)));
    }

    // VOTE
    function vote(like) {
        const card = cards[index];
        if (!card || busy) return;
        busy = true;

        stamp(card, like ? 100 : -100);
        card.classList.add(like ? 'swipe-right' : 'swipe-left');
        card.dataset.leaving = '1';
        if (like) liked.push(card);
        index++;
        window.onVote?.(card.dataset.id, like);

        // aakyat na agad yung susunod na card habang lumilipad palayo yung luma
        layout();
        setTimeout(() => {
            card.hidden = true;
            delete card.dataset.leaving;
            busy = false;
            checkEnd();
        }, 300);
    }

    // BUTTONS
    document.getElementById('like')?.addEventListener('click', () => vote(true));
    document.getElementById('pass')?.addEventListener('click', () => vote(false));

    // DRAG
    // gumagana sa mouse tsaka touch, pag lumagpas ng 100px yung drag, vote na 'yon
    // yung nasa taas lang ang pwedeng hilahin
    cards.forEach(card => {
        let dragging = false, startX = 0, dx = 0;

        card.addEventListener('pointerdown', e => {
            if (busy || card !== cards[index]) return;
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
            stamp(card, dx);
        });

        card.addEventListener('pointerup', () => {
            if (!dragging) return;
            dragging = false;
            card.style.transition = '';
            // lagpas 100px = vote (lilipad mula kung nasaan na yung card), kung hindi, balik sa gitna
            if (Math.abs(dx) > 100) {
                vote(dx > 0);
            } else {
                card.style.transform = '';
                stamp(card, 0);
            }
            dx = 0;
        });

        // na-cancel yung drag (hal. may notification), ibalik lang sa gitna
        card.addEventListener('pointercancel', () => {
            dragging = false;
            dx = 0;
            card.style.transition = '';
            card.style.transform = '';
            stamp(card, 0);
        });
    });

    layout();
    checkEnd();
});
