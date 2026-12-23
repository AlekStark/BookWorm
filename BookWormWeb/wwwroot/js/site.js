document.addEventListener('DOMContentLoaded', function () {
    var filterForm = document.getElementById('filter-form');
    var statusFilter = document.getElementById('statusFilter');

    if (statusFilter && filterForm) {
        statusFilter.addEventListener('change', function () {
            filterForm.requestSubmit();
        });
    }
});

