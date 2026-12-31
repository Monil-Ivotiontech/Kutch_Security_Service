(function () {
    // Mobile navigation
    var toggle = document.querySelector('.nav-toggle');
    var nav = document.getElementById('nav');
    if (toggle && nav) {
        toggle.addEventListener('click', function () {
            var open = nav.classList.toggle('open');
            toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
    }

    // Reveal-on-scroll and bar animation
    var items = document.querySelectorAll('.reveal, .bars');
    if ('IntersectionObserver' in window) {
        var io = new IntersectionObserver(function (entries) {
            entries.forEach(function (e) {
                if (e.isIntersecting) { e.target.classList.add('in-view'); io.unobserve(e.target); }
            });
        }, { threshold: 0.15 });
        items.forEach(function (el) { io.observe(el); });
    } else {
        items.forEach(function (el) { el.classList.add('in-view'); });
    }

    // Animated counters
    document.querySelectorAll('[data-count]').forEach(function (el) {
        var target = parseFloat(el.getAttribute('data-count'));
        var decimals = (el.getAttribute('data-count').split('.')[1] || '').length;
        var done = false;
        var run = function () {
            if (done) return; done = true;
            var start = null, dur = 1400;
            function step(t) {
                if (start === null) start = t;
                var p = Math.min((t - start) / dur, 1);
                el.textContent = (target * (1 - Math.pow(1 - p, 3))).toFixed(decimals);
                if (p < 1) requestAnimationFrame(step);
            }
            requestAnimationFrame(step);
        };
        if ('IntersectionObserver' in window) {
            new IntersectionObserver(function (es, o) { if (es[0].isIntersecting) { run(); o.disconnect(); } }).observe(el);
        } else { run(); }
    });

    // Hero slideshow
    var slides = document.querySelectorAll('.hero-slides .slide');
    if (slides.length > 1 && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
        var cur = 0;
        setInterval(function () {
            slides[cur].classList.remove('active');
            cur = (cur + 1) % slides.length;
            slides[cur].classList.add('active');
        }, 5500);
    }

    // Gallery: category filter + lightbox with prev/next, keyboard and swipe
    var lb = document.getElementById('lightbox');
    if (lb) {
        var img = lb.querySelector('img'), cap = lb.querySelector('p');
        var figs = Array.prototype.slice.call(document.querySelectorAll('.gallery figure'));
        var idx = 0;
        var visible = function () { return figs.filter(function (f) { return !f.hidden; }); };

        document.querySelectorAll('.filters .chip').forEach(function (btn) {
            btn.addEventListener('click', function () {
                document.querySelectorAll('.filters .chip').forEach(function (b) { b.classList.toggle('is-on', b === btn); });
                var k = btn.getAttribute('data-filter');
                figs.forEach(function (f) { f.hidden = !(k === 'all' || f.getAttribute('data-cat') === k); });
                document.querySelector('.gallery').classList.toggle('filtered', k !== 'all');
            });
        });

        var show = function (i) {
            var v = visible(); if (!v.length) return;
            idx = (i + v.length) % v.length;
            img.src = v[idx].querySelector('img').getAttribute('data-full');
            img.alt = v[idx].querySelector('img').alt;
            cap.textContent = (v[idx].querySelector('figcaption') ? v[idx].querySelector('figcaption').textContent : '') + '  (' + (idx + 1) + ' / ' + v.length + ')';
        };
        var open = function (f) { show(visible().indexOf(f)); lb.classList.add('open'); document.body.style.overflow = 'hidden'; };
        var close = function () { lb.classList.remove('open'); document.body.style.overflow = ''; };

        figs.forEach(function (f) {
            f.addEventListener('click', function () { open(f); });
            f.addEventListener('keydown', function (e) { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); open(f); } });
        });
        lb.querySelector('.lb-prev').addEventListener('click', function (e) { e.stopPropagation(); show(idx - 1); });
        lb.querySelector('.lb-next').addEventListener('click', function (e) { e.stopPropagation(); show(idx + 1); });
        lb.querySelector('.lb-close').addEventListener('click', close);
        lb.addEventListener('click', function (e) { if (e.target === lb) close(); });
        document.addEventListener('keydown', function (e) {
            if (!lb.classList.contains('open')) return;
            if (e.key === 'Escape') close();
            if (e.key === 'ArrowLeft') show(idx - 1);
            if (e.key === 'ArrowRight') show(idx + 1);
        });
        var x0 = null;
        lb.addEventListener('touchstart', function (e) { x0 = e.touches[0].clientX; }, { passive: true });
        lb.addEventListener('touchend', function (e) {
            if (x0 === null) return;
            var dx = e.changedTouches[0].clientX - x0; x0 = null;
            if (Math.abs(dx) > 50) show(idx + (dx < 0 ? 1 : -1));
        });
    }
})();
