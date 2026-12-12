// StageClassification page interactions
// Loaded from same-origin script file (CSP compliant)

document.addEventListener('DOMContentLoaded', function () {
    const stageSelector = document.getElementById('stageSelector');
    const classFilter = document.getElementById('classFilter');

    if (stageSelector) {
        stageSelector.addEventListener('change', function () {
            const rallyRowKey = stageSelector.dataset.rallyRowKey;
            const classId = classFilter ? classFilter.value : '';
            const classParam = classId ? '&classId=' + encodeURIComponent(classId) : '';
            window.location.href = '/StageClassification?id=' + encodeURIComponent(rallyRowKey) + '&stageSeq=' + encodeURIComponent(this.value) + classParam;
        });
    }

    if (classFilter) {
        classFilter.addEventListener('change', function () {
            const rallyRowKey = classFilter.dataset.rallyRowKey;
            const stageSeq = document.getElementById('stageSelector')?.value || '';
            window.location.href = '/StageClassification?id=' + encodeURIComponent(rallyRowKey) + '&stageSeq=' + encodeURIComponent(stageSeq) + '&classId=' + encodeURIComponent(this.value);
        });
    }
});