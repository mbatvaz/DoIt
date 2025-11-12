const popup = document.getElementById('errorPopup');
const message = popup.textContent.trim();
if (message) {
    popup.classList.add('show');
    setTimeout(() => {
        popup.classList.remove('show');
        popup.classList.add('hide');
    }, 7000);
}