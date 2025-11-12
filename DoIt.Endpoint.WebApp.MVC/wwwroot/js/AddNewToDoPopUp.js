const openAdd = document.getElementById('openAdd');
const addModal = document.getElementById('addModal');
const closeModal = document.getElementById('closeModal');

openAdd.addEventListener('click', () => {
    addModal.classList.add('active');
});

closeModal.addEventListener('click', () => {
    addModal.classList.remove('active');
});