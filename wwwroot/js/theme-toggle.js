// Theme toggle functionality
// Loaded from same-origin script file (CSP compliant)

document.addEventListener('DOMContentLoaded', function () {
    const toggleButton = document.getElementById('themeToggle');
    const toggleButtonDesktop = document.getElementById('themeToggleDesktop');
    
    if (toggleButton) {
        toggleButton.addEventListener('click', toggleTheme);
    }
    if (toggleButtonDesktop) {
        toggleButtonDesktop.addEventListener('click', toggleTheme);
    }
    // Initial icon visibility
    updateThemeIcons();
});

// Theme toggle function - called by button click event listener
function toggleTheme() {
    const html = document.documentElement;
    const currentTheme = html.getAttribute('data-bs-theme');
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    html.setAttribute('data-bs-theme', newTheme);
    localStorage.setItem('theme', newTheme);
    updateThemeIcons();
}

// Update theme toggle icon visibility
function updateThemeIcons() {
    const html = document.documentElement;
    const theme = html.getAttribute('data-bs-theme');
    
    // Mobile/tablet toggle
    const lightIcon = document.querySelector('#themeToggle .theme-icon-light');
    const darkIcon = document.querySelector('#themeToggle .theme-icon-dark');
    if (lightIcon && darkIcon) {
        if (theme === 'dark') {
            lightIcon.style.display = 'none';
            darkIcon.style.display = 'inline';
        } else {
            lightIcon.style.display = 'inline';
            darkIcon.style.display = 'none';
        }
    }
    
    // Desktop toggle
    const lightIconDesktop = document.querySelector('#themeToggleDesktop .theme-icon-light');
    const darkIconDesktop = document.querySelector('#themeToggleDesktop .theme-icon-dark');
    if (lightIconDesktop && darkIconDesktop) {
        if (theme === 'dark') {
            lightIconDesktop.style.display = 'none';
            darkIconDesktop.style.display = 'inline';
        } else {
            lightIconDesktop.style.display = 'inline';
            darkIconDesktop.style.display = 'none';
        }
    }
}

// Initialize theme on load
(function () {
    const savedTheme = localStorage.getItem('theme');
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    const theme = savedTheme || (prefersDark ? 'dark' : 'light');
    document.documentElement.setAttribute('data-bs-theme', theme);
})();