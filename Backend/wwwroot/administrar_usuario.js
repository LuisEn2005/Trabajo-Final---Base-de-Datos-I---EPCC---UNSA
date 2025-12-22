document.addEventListener('DOMContentLoaded', () => {
    const boton = document.getElementById("agregar_usuario");
    const popup = document.getElementById("popup");
    const cerrar = document.getElementById("cerrar");

    boton.onclick = () => popup.style.display = "flex";
    cerrar.onclick = () => popup.style.display = "none";
    window.onclick = (e) => { if (e.target === popup) popup.style.display = "none"; };

    const fotoInput = document.getElementById('foto');
    const fileNameSpan = document.getElementById('file-name');
    const photoPreview = document.getElementById('photo-preview');

    fotoInput.addEventListener('change', () => {
        if (fotoInput.files.length > 0) {
            fileNameSpan.textContent = fotoInput.files[0].name;
            const reader = new FileReader();
            reader.onload = e => {
                photoPreview.innerHTML = `<img src="${e.target.result}" />`;
            };
            reader.readAsDataURL(fotoInput.files[0]);
        } else {
            fileNameSpan.textContent = 'No file selected.';
            photoPreview.innerHTML = `<i class="fas fa-user-circle"></i>`;
        }
    });

    const usersTableBody = document.getElementById('usersTableBody');

    async function fetchUsers() {
        try {
            const response = await fetch('/api/Usuario');
            const users = await response.json();

            renderTable(users);
        } catch (error) {
            usersTableBody.innerHTML =
                `<tr><td colspan="11">Error al cargar usuarios</td></tr>`;
        }
    }

    function renderTable(users) {
        usersTableBody.innerHTML = '';

        if (!users.length) {
            usersTableBody.innerHTML =
                `<tr><td colspan="11">Sin usuarios registrados</td></tr>`;
            return;
        }

        users.forEach((u, i) => {
            usersTableBody.innerHTML += `
                <tr>
                    <td>${i + 1}</td>
                    <td>${u.userName ?? ''}</td>
                    <td>${u.nombresUsuario ?? ''}</td>
                    <td>${u.apellidosUsuario ?? ''}</td>
                    <td>${u.tipoDoc ?? ''}</td>
                    <td>${u.numDoc ?? ''}</td>
                    <td>${u.perfil ?? ''}</td>
                    <td>${u.status ?? ''}</td>
                    <td>${u.fechaUltimoLogin ?? ''}</td>
                    <td>
                        <button class="delete-btn" data-id="${u.idUsuario}">❌</button>
                    </td>
                </tr>
            `;
        });

        document.querySelectorAll('.delete-btn').forEach(btn => {
            btn.onclick = async () => {
                if (confirm('¿Eliminar usuario?')) {
                    await fetch(`/api/Usuario/${btn.dataset.id}`, { method: 'DELETE' });
                    fetchUsers();
                }
            };
        });
    }

    const form = document.getElementById('formAgregarUsuario');

    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        const usuario = {
            nombresUsuario: document.getElementById('nombre').value,
            apellidosUsuario: document.getElementById('apellidos').value,
            tipoDoc: document.getElementById('tipo_documento').value,
            numDoc: document.getElementById('numero_documento').value,
            userName: document.getElementById('usuario').value,
            password: document.getElementById('contrasena').value,
            genero: document.getElementById('genero').value,
            perfil: document.getElementById('perfil').value,

            status: 'ACT',
            fechaCreacion: new Date().toISOString(),
            fechaUltimoLogin: new Date().toISOString(),
            foto: ''
        };

        try {
            const response = await fetch('/api/Usuario', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(usuario)
            });

            if (!response.ok) {
                const errorText = await response.text();
                console.error(errorText);
                throw new Error();
            }

            alert('Usuario registrado correctamente');

            form.reset();
            popup.style.display = 'none';
            fetchUsers();

        } catch (error) {
            console.error(error);
            alert('No se pudo guardar el usuario');
        }
    });

    fetchUsers();
});
