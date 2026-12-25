// Account menu - click/toggle only, no keyboard navigation
// (Keyboard navigation was stealing focus from search input)

document.addEventListener('DOMContentLoaded', function () {
    const accountMenus = document.querySelectorAll('.account-menu');

    accountMenus.forEach(function (menu) {
        const trigger = menu.querySelector('.account-menu__trigger');
        const dropdown = menu.querySelector('.account-menu__dropdown');

        if (!trigger || !dropdown) return;

        // Toggle on click
        trigger.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();
            const isExpanded = trigger.getAttribute('aria-expanded') === 'true';
            if (isExpanded) {
                closeDropdown();
            } else {
                openDropdown();
            }
        });

        function openDropdown() {
            dropdown.classList.add('show');
            trigger.setAttribute('aria-expanded', 'true');
        }

        function closeDropdown() {
            dropdown.classList.remove('show');
            trigger.setAttribute('aria-expanded', 'false');
        }

        // Close on outside click
        document.addEventListener('click', function (e) {
            if (!menu.contains(e.target)) {
                closeDropdown();
            }
        });

        // Close on trigger blur (with delay to allow click on dropdown)
        trigger.addEventListener('blur', function () {
            setTimeout(function () {
                if (!dropdown.contains(document.activeElement)) {
                    closeDropdown();
                }
            }, 100);
        });
    });
});
