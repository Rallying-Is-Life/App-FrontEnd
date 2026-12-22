/* Drawer and Sidebar behavior: open/close, focus trap, Escape-to-close, focus restoration, scroll lock. */
(function() {
    'use strict';

    var body = document.body;
    var sidebar = document.getElementById('sidebar');
    var drawer = document.getElementById('drawer');
    var overlay = document.querySelector('#drawer .overlay');
    var drawerToggle = document.getElementById('drawer-toggle');

    // Desktop: persistent sidebar (>=992px). Mobile/tablet: off-canvas drawer (<992px).
    function isDesktop() {
        return window.innerWidth >= 992;
    }

    // Apply visibility per breakpoint
    function applyLayout() {
        if (isDesktop()) {
            if (sidebar) sidebar.style.display = 'block';
            if (drawer) drawer.style.display = 'none';
        } else {
            if (sidebar) sidebar.style.display = 'none';
            if (drawer) drawer.style.display = 'block';
        }
    }

    // Open drawer (mobile/tablet only)
    function openDrawer() {
        body.classList.add('drawer-open');
        if (drawer) drawer.style.transform = 'translateX(0)';
        if (overlay) overlay.style.display = 'block';
        document.body.style.overflow = 'hidden';
        if (drawerToggle) drawerToggle.focus();
    }

    // Close drawer
    function closeDrawer() {
        body.classList.remove('drawer-open');
        if (drawer) drawer.style.transform = 'translateX(-100%)';
        if (overlay) overlay.style.display = 'none';
        document.body.style.overflow = '';
        if (drawerToggle) drawerToggle.focus();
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

    // Apply layout on load and resize
    applyLayout();
    window.addEventListener('resize', applyLayout);
    document.addEventListener('DOMContentLoaded', function() {
        applyLayout();
    });
})();