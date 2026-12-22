/* Drawer and Sidebar behavior: open/close, focus trap, Escape-to-close, focus restoration, scroll lock.
   Uses CSS class toggling (drawer-open on body) instead of inline styles for CSP compliance. */
(function() {
    'use strict';

    var body = document.body;
    var drawer = document.getElementById('drawer');
    var overlay = document.getElementById('drawer-overlay');
    var drawerToggle = document.getElementById('drawer-toggle');

    // Desktop: persistent sidebar (>=992px). Mobile/tablet: off-canvas drawer (<992px).
    function isDesktop() {
        return window.innerWidth >= 992;
    }

    // Open drawer (mobile/tablet only)
    function openDrawer() {
        body.classList.add('drawer-open');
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
        body.classList.remove('drawer-open');
        if (drawer) {
            drawer.setAttribute('aria-hidden', 'true');
            drawer.setAttribute('inert', '');
        }
        if (drawerToggle) {
            drawerToggle.setAttribute('aria-expanded', 'false');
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
            if (window.innerWidth >= 992) return; // desktop: navbar-toggler handles it
            toggleDrawer();
        });
    }

    // Close button inside drawer
    var closeDrawerBtn = document.getElementById('drawer-close');
    if (closeDrawerBtn) {
        closeDrawerBtn.addEventListener('click', closeDrawer);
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