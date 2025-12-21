const menu = document.getElementById('menu');
const sidebar = document.getElementById('sidebar');
const brandText = document.querySelector('.brand h3'); // selecciona tu SYS-Marlene

menu.addEventListener('click', () => {
    sidebar.classList.toggle('menu-toggle');

    // Mostrar/ocultar el h3 según el estado del sidebar
    if (sidebar.classList.contains('menu-toggle')) {
        brandText.style.display = 'inline';
    } else {
        brandText.style.display = 'none';
    }
});