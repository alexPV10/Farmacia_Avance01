$(document).ready(function () {

    // 1. LÓGICA PARA MOSTRAR/OCULTAR CONTRASEÑAS (EL OJITO)
    // Funciona para los tres campos de contraseña
    $(".show-pass").on("click", function () {
        const input = $(this).closest(".input-group").find("input");
        const icon = $(this).find("i");

        if (input.attr("type") === "password") {
            input.attr("type", "text");
            icon.removeClass("fa-eye").addClass("fa-eye-slash");
        } else {
            input.attr("type", "password");
            icon.removeClass("fa-eye-slash").addClass("fa-eye");
        }
    });

    // 2. BOTÓN ACTUALIZAR CONTRASEÑA (Disponible para todos los roles)
    $("#btnActualizarClave").click(function () {

        const claveActual = $("#txtClaveActual").val().trim();
        const claveNueva = $("#txtClaveNueva").val().trim();
        const confirmarClave = $("#txtConfirmarClave").val().trim();

        // Validaciones básicas de cliente
        if (claveActual === "" || claveNueva === "" || confirmarClave === "") {
            toastr.warning("Debe completar todos los campos de contraseña");
            return;
        }

        if (claveNueva !== confirmarClave) {
            toastr.warning("La nueva contraseña y su confirmación no coinciden");
            return;
        }

        if (claveNueva.length < 6) {
            toastr.warning("La nueva contraseña debe tener al menos 6 caracteres");
            return;
        }

        // Mostrar loading en el botón
        $("#btnActualizarClave").LoadingOverlay("show");

        const modelo = {
            claveActual: claveActual,
            claveNueva: claveNueva
        };

        // Cambiar la URL según el nombre de tu controlador (Home o Usuario)
        fetch("/Home/CambiarClave", {
            method: "POST",
            headers: { "Content-Type": "application/json; charset=utf-8" },
            body: JSON.stringify(modelo)
        })
            .then(response => {
                $("#btnActualizarClave").LoadingOverlay("hide");
                return response.ok ? response.json() : Promise.reject(response);
            })
            .then(responseJson => {
                if (responseJson.estado) {
                    swal("Éxito!", "Tu contraseña ha sido actualizada correctamente", "success");
                    $("#formCambiarClave")[0].reset(); // Limpiar el formulario
                } else {
                    swal("Lo sentimos", responseJson.mensaje, "error");
                }
            })
            .catch(error => {
                $("#btnActualizarClave").LoadingOverlay("hide");
                swal("Error", "No se pudo procesar la solicitud", "error");
                console.error("Error en CambiarClave:", error);
            });
    });

    // 3. BOTÓN GUARDAR CAMBIOS (Solo se ejecuta si el botón existe en el HTML - ROL ADMIN)
    // Esto evita que el JS de error cuando un Vendedor o Contador entra al perfil
    if ($("#btnGuardarCambios").length > 0) {

        $("#btnGuardarCambios").click(function () {

            const modelo = {
                correo: $("#txtCorreoPerfil").val().trim(),
                telefono: $("#txtTelefonoPerfil").val().trim()
            };

            if (modelo.correo === "" || modelo.telefono === "") {
                toastr.warning("El correo y el teléfono no pueden estar vacíos");
                return;
            }

            $("#btnGuardarCambios").LoadingOverlay("show");

            fetch("/Home/GuardarPerfil", {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify(modelo)
            })
                .then(response => {
                    $("#btnGuardarCambios").LoadingOverlay("hide");
                    return response.ok ? response.json() : Promise.reject(response);
                })
                .then(responseJson => {
                    if (responseJson.estado) {
                        swal("Éxito!", "Los datos de perfil han sido actualizados", "success");
                    } else {
                        swal("Error", responseJson.mensaje, "error");
                    }
                })
                .catch(error => {
                    $("#btnGuardarCambios").LoadingOverlay("hide");
                    console.error("Error en GuardarPerfil:", error);
                });
        });
    }
});



/* 
   Maneja la interacción de la vista de perfil, permitiendo la visualización dinámica 
   de contraseñas (toggle eye), la validación y actualización de credenciales de acceso, 
   y la modificación de datos de contacto (correo/teléfono) mediante peticiones AJAX. 
   Incluye controles de interfaz como overlays de carga y notificaciones emergentes.
*/