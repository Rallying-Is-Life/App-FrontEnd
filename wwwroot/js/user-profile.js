// UserProfile region visibility toggle
// Loaded from same-origin script file (CSP compliant)

document.addEventListener('DOMContentLoaded', function () {
    const countrySelect = document.getElementById('countrySelect');
    const regionSelect = document.getElementById('regionSelect');
    const showRegionCheckbox = document.getElementById('showRegion');

    function updateRegionVisibility() {
        const isGB = countrySelect.value === 'GB';
        regionSelect.disabled = !isGB;
        showRegionCheckbox.disabled = !isGB;
        showRegionCheckbox.checked = isGB;
    }

    countrySelect.addEventListener('change', updateRegionVisibility);
    updateRegionVisibility();
});