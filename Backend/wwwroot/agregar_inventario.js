document.addEventListener("DOMContentLoaded", () => {

  const btnGuardar = document.querySelector(".btn-save");

  btnGuardar.addEventListener("click", async () => {

    const producto = {
      codigo: document.getElementById("codigo").value,
      taco: document.getElementById("taco").value,
      ubicacion: document.getElementById("ubicacion").value,
      descripcion: document.getElementById("descripcion").value,
      stock: parseInt(document.getElementById("stock").value),
      precioCompra: parseFloat(document.getElementById("precio_de_comprar").value),
      precioVenta: parseFloat(document.getElementById("precio_de_venta").value)
    };

    try {
      const response = await fetch("http://localhost:5279/api/Producto", {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify(producto)
      });

      if (!response.ok) {
        throw new Error("Error al guardar producto");
      }

      alert("Producto registrado correctamente");
      limpiarFormulario();

    } catch (error) {
      console.error(error);
      alert("No se pudo guardar el producto");
    }
  });

});

function limpiarFormulario() {
  document.querySelectorAll("input[type='text'], input[type='number']").forEach(i => i.value = "");
}
