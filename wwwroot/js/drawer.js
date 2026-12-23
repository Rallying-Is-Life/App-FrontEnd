/* Drawer and Sidebar behavior: open/close, focus trap, Escape-to-close, focus restoration, scroll lock.
   Uses CSS class toggling (drawer-open on body) + JS animation for transform (CSS transition cascade issues). */
(function() {
    'use strict';

    var body = document.body;
    var drawer = document.getElementById('drawer');
    var overlay = document.getElementById('drawer-overlay');
    var drawerToggle = document.getElementById('drawer-toggle');

    // Breakpoint: 992px (Bootstrap LG)
    var BREAKPOINT = 992;
    var mql = window.matchMedia('(min-width: ' + BREAKPOINT + 'px)');

    // Animation duration in ms
    var ANIMATION_DURATION = 250;

    // Desktop: persistent sidebar (>=992px). Mobile/tablet: off-canvas drawer (<992px).
    function isDesktop() {
        return window.innerWidth >= BREAKPOINT;
    }

    // Animate drawer transform
    function animateDrawer(open) {
        if (!drawer) return;
        var targetTransform = open ? 'translateX(0)' : 'translateX(-100%)';
        // Respect prefers-reduced-motion
        var prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        if (prefersReducedMotion) {
            drawer.style.transform = targetTransform;
            return;
        }
        drawer.animate(
            { transform: targetTransform },
            { duration: ANIMATION_DURATION, easing: 'ease', fill: 'forwards' }
        );
    }

    // Close drawer and reset state (used for breakpoint transitions)
    function closeDrawerAndReset() {
        body.classList.remove('drawer-open');
        animateDrawer(false);
        if (drawer) {
            drawer.setAttribute('aria-hidden', 'true');
            drawer.setAttribute('inert', '');
        }
        if (drawerToggle) {
            drawerToggle.setAttribute('aria-expanded', 'false');
        }
    }

    // Open drawer (mobile/tablet only)
    function openDrawer() {
        if (isDesktop()) return; // Safety: never open on desktop
        body.classList.add('drawer-open');
        animateDrawer(true);
        if (drawer) {
            drawer.setAttribute('aria-hidden', 'false');
            drawer.removeAttribute('inert');
        }
        if (drawerToggle) {
            drawerToggle.setAttribute('aria-expanded', 'true');
            drawerToggle.focus();
        }
    }

    // Close drawer
    function closeDrawer() {
        closeDrawerAndReset();
        if (drawerToggle) {
            drawerToggle.focus();
        }
    }

    // Toggle drawer
    function toggleDrawer() {
        if (body.classList.contains('drawer-open')) {
            closeDrawer();
        } else {
            openDrawer();
        }
    }

    // Focus trap: keep Tab focus inside drawer when open
    function focusTrap(e) {
        if (body.classList.contains('drawer-open') && drawer) {
            var focusable = drawer.querySelectorAll('a[href], button, input, select, textarea, [tabindex]:not([tabindex="-1"])');
            if (focusable.length === 0) return;
            var first = focusable[0];
            var last = focusable[focusable.length - 1];
            if (e.shiftKey && document.activeElement === first) {
                e.preventDefault();
                last.focus();
            } else if (!e.shiftKey && document.activeElement === last) {
                e.preventDefault();
                first.focus();
            }
        }
    }

    // Escape-to-close
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            focusTrap(e);
            if (body.classList.contains('drawer-open')) {
                closeDrawer();
            }
        }
    });

    // Close on overlay click
    document.addEventListener('click', function(e) {
        if (body.classList.contains('drawer-open') && overlay && overlay.contains(e.target)) {
            closeDrawer();
        }
    });

    // Toggle via drawer-toggle button (mobile/tablet only)
    if (drawerToggle) {
        drawerToggle.addEventListener('click', function() {
            if (isDesktop()) return; // desktop: navbar-toggler handles it
            toggleDrawer();
        });
    }

    // Close button inside drawer
    var closeDrawerBtn = document.getElementById('drawer-close');
    if (closeDrawerBtn) {
        closeDrawerBtn.addEventListener('click', closeDrawer);
    }

    // Breakpoint change handler: clean up drawer state when crossing 992px
    function onBreakpointChange(e) {
        if (e.matches) {
            // Mobile -> Desktop: close drawer if open, remove scroll lock
            closeDrawerAndReset();
        } else {
            // Desktop -> Mobile: ensure drawer is closed and inert
            closeDrawerAndReset();
        }
    }

    // Use matchMedia for reliable breakpoint detection
    if (mql.addEventListener) {
        mql.addEventListener('change', onBreakpointChange);
    } else if (mql.addListener) {
        // Safari <14
        mql.addListener(onBreakpointChange);
    }

    // Initial ARIA state: drawer starts closed and inert
    if (drawer) {
        drawer.setAttribute('aria-hidden', 'true');
        drawer.setAttribute('inert', '');
    }
    if (drawerToggle) {
        drawerToggle.setAttribute('aria-expanded', 'false');
    }
})();