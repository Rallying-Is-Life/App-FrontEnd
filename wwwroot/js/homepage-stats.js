// Homepage stats fetcher - loads statistics from API on page load
// Loaded from same-origin script file (CSP compliant)

document.addEventListener('DOMContentLoaded', function () {
    const meta = document.querySelector('meta[name="rally-api-base-url"]');
    const apiBase = meta ? meta.getAttribute('content') : null;
    if (!apiBase) {
        console.error("ApiBaseUrl not configured (meta[name='rally-api-base-url'] not found)");
        return;
    }

    fetch(apiBase + '/stats')
        .then(r => {
            if (!r.ok) throw new Error("HTTP " + r.status);
            return r.json();
        })
        .then(d => {
            document.getElementById('clubs-count').textContent = d.clubs;
            document.getElementById('rallies-count').textContent = d.rallies;
            document.getElementById('cars-count').textContent = d.cars;
            document.getElementById('drivers-count').textContent = d.drivers;
            document.getElementById('rescue-units-count').textContent = d.rescueUnits;
            document.getElementById('recovery-units-count').textContent = d.recoveryUnits;
            document.getElementById('coDrivers-count').textContent = d.coDrivers;
        })
        .catch(err => {
            console.error("Failed to load stats:", err);
        });
});