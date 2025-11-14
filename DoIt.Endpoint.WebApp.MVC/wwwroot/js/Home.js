// باز و بسته کردن Modal
function openTaskModal() {
    document.getElementById('taskModal').style.opacity = '1';
    document.getElementById('taskModal').style.visibility = 'visible';
}

function closeTaskModal() {
    document.getElementById('taskModal').style.opacity = '0';
    document.getElementById('taskModal').style.visibility = 'hidden';
}

// نمایش input برای افزودن دسته‌بندی
function showAddCategory() {
    var input = document.getElementById('newCategoryInput');
    input.classList.toggle('show');
    if (input.classList.contains('show')) {
        document.getElementById('categoryInput').focus();
    }
}

// فعال‌سازی دکمه‌های فیلتر
document.addEventListener('DOMContentLoaded', function () {
    var filterLabels = document.querySelectorAll('.filter-section label');
    filterLabels.forEach(function (label) {
        label.addEventListener('click', function () {
            filterLabels.forEach(function (l) {
                l.classList.remove('active');
            });
            this.classList.add('active');
        });
    });
});