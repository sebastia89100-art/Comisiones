// pedidos.js
document.addEventListener("DOMContentLoaded", function () {
    const btnMostrar = document.getElementById("btnMostrarFormulario");
    const modal = document.getElementById("modalPedido");
    const form = document.getElementById("formularioPedido");
    const mensaje = document.getElementById("mensajeExito");
    const btnCerrar = document.getElementById("btnCerrar");
    const btnCancelar = document.getElementById("btnCancelar"); // <- CORRECCIÓN: agregar esta línea

    // Abrir modal
    btnMostrar.addEventListener("click", () => {
        modal.style.display = "flex";
    });

    // Enviar formulario con AJAX
    form.addEventListener("submit", function (e) {
        e.preventDefault();

        const formData = new FormData(form);

        fetch('/Pedidos/Enviar', {
            method: 'POST',
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    mensaje.innerText = "Pedido enviado con éxito!";
                    form.style.display = "none";
                    mensaje.style.display = "block";
                    btnCerrar.style.display = "block";
                } else {
                    alert("Error al enviar el pedido: " + data.message);
                }
            })
            .catch(err => alert("Error al enviar el pedido: " + err));
    });

    // Cerrar modal desde "Cerrar"
    btnCerrar.addEventListener("click", () => {
        modal.style.display = "none";
        form.reset();
        form.style.display = "block";
        mensaje.style.display = "none";
        btnCerrar.style.display = "none";
    });6

    // Cerrar modal desde "Cancelar"
    btnCancelar.addEventListener("click", () => {
        modal.style.display = "none";
        form.reset();
        form.style.display = "block";
        mensaje.style.display = "none";
        btnCerrar.style.display = "none";
    });
});
