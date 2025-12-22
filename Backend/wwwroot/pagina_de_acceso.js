document.getElementById('loginForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const userName = document.getElementById('username').value;
    const password = document.getElementById('password').value;

    try {
        const response = await fetch('/api/Usuario/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ userName, password })
        });

        if (!response.ok) {
            alert('Usuario o contraseña incorrectos');
            return;
        }

        const usuario = await response.json();

        // Guardar sesión
        sessionStorage.setItem('usuario', JSON.stringify(usuario));

        // Redirección por perfil
        if (usuario.perfil === 'admin') {
            window.location.href = 'pagina_de_inicio.html';
        } else {
            window.location.href = 'pagina_de_inicio.html'; // luego lo diferenciamos
        }

    } catch (error) {
        console.error(error);
        alert('Error al conectar con el servidor');
    }
});

