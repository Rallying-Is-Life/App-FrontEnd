// Image error handling - hides images that fail to load
// Uses event delegation to avoid inline onerror handlers (blocked by CSP)
// Registered immediately (not on DOMContentLoaded) to catch early image errors

document.body.addEventListener('error', function (e) {
    if (e.target.tagName === 'IMG' && e.target.classList.contains('ril-img-hide-on-error')) {
        e.target.classList.add('ril-img-hidden');
    }
}, true); // Use capture phase to catch error events (which don't bubble)
