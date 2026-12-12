// Image error handling - hides images that fail to load
// Uses event delegation to avoid inline onerror handlers (blocked by CSP)

document.addEventListener('DOMContentLoaded', function () {
    // Handle image load errors for elements with .ril-img-hide-on-error class
    document.body.addEventListener('error', function (e) {
        if (e.target.tagName === 'IMG' && e.target.classList.contains('ril-img-hide-on-error')) {
            e.target.style.display = 'none';
        }
    }, true); // Use capture phase to catch error events (which don't bubble)
});