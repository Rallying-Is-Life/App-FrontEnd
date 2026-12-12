// Theme toggle functionality
// Loaded from same-origin script file (CSP compliant)

document.addEventListener('DOMContentLoaded', function () {
    const toggleButton = document.querySelector('button[aria-label="Toggle theme"], button:has-text("Light/Dark")');
    if (toggleButton) {
        toggleButton.addEventListener('click', toggleTheme);
    }
});

// Theme toggle function - called by button click event listener
function toggleTheme() {
    const html = document.documentElement;
    const currentTheme = html.getAttribute('data-bs-theme');
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    html.setAttribute('data-bs-theme', newTheme);
    localStorage.setItem('theme', newTheme);
}

// Initialize theme on load
(function () {
    const savedTheme = localStorage.getItem('theme');
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    const theme = savedTheme || (prefersDark ? 'dark' : 'light');
    document.documentElement.setAttribute('data-bs-theme', theme);
})();