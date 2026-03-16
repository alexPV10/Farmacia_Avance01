$(document).ready(function () {
    console.log("✅ Negocio.js cargado correctamente");

    // obtiene los datos del negocio del servidor
    function cargarDatosNegocio() {
        $.ajax({
            url: "/Negocio/Obtener",
            type: "GET",
            success: function (data) {
                // llena los campos del formulario con los datos recibidos
                $("#txtNombre").val(data.nombreComercial || "");
                $("#txtRazon").val(data.razonSocial || "");
                $("#txtNit").val(data.nit || "");
                $("#txtNrc").val(data.nrc || "");
                $("#txtCorreo").val(data.correo || "");
                $("#txTelefono").val(data.telefono || "");
                $("#txtDireccion").val(data.direccion || "");
                $("#txtGiro").val(data.giro || "");
                // pone el impuesto sin el simbolo de porcentaje
                $("#txtImpuesto").val(data.impuesto || "13");
            },
            error: function () {
                console.error("Error al cargar datos del negocio");
            }
        });
    }

    // cuando dan click en guardar cambios
    $("#btnGuardarCambios").click(function () {
        // valida que el nombre comercial no este vacio
        if (!$("#txtNombre").val().trim()) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'El nombre comercial es obligatorio',
                confirmButtonColor: '#1b2861'
            });
            return;
        }

        // valida que el nit no este vacio
        if (!$("#txtNit").val().trim()) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'El NIT es obligatorio',
                confirmButtonColor: '#1b2861'
            });
            return;
        }

        // pide la contraseña para confirmar la accion
        Swal.fire({
            title: '¿Guardar cambios?',
            text: 'Los datos del negocio se actualizarán. Esta acción requiere autenticación.',
            icon: 'question',
            input: 'password',
            inputLabel: 'Ingrese su contraseña para confirmar',
            inputPlaceholder: '••••••••',
            inputAttributes: {
                autocapitalize: 'off',
                autocorrect: 'off'
            },
            showCancelButton: true,
            confirmButtonColor: '#1b2861',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Sí, guardar cambios',
            cancelButtonText: 'Cancelar',
            preConfirm: (password) => {
                if (!password) {
                    Swal.showValidationMessage('Debe ingresar su contraseña');
                    return false;
                }
                return password;
            }
        }).then((result) => {
            if (result.isConfirmed) {
                guardarDatos(result.value);
            }
        });
    });

    // envia los datos al servidor para guardarlos
    function guardarDatos(password) {
        // convierte el impuesto a numero, si no puede usa 13 por defecto
        let impuesto = parseFloat($("#txtImpuesto").val()) || 13;

        // prepara el objeto con todos los datos del formulario
        const datos = {
            nombreComercial: $("#txtNombre").val().trim(),
            razonSocial: $("#txtRazon").val().trim(),
            nit: $("#txtNit").val().trim(),
            nrc: $("#txtNrc").val().trim(),
            correo: $("#txtCorreo").val().trim(),
            telefono: $("#txTelefono").val().trim(),
            direccion: $("#txtDireccion").val().trim(),
            giro: $("#txtGiro").val().trim(),
            impuesto: impuesto
        };

        // muestra la pantalla de carga
        $.LoadingOverlay("show");

        $.ajax({
            url: "/Negocio/Guardar",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(datos),
            headers: {
                'Password': password
            },
            success: function (response) {
                // oculta la pantalla de carga
                $.LoadingOverlay("hide");

                if (response.estado) {
                    // si todo salio bien muestra mensaje de exito y recarga los datos
                    Swal.fire({
                        icon: 'success',
                        title: '¡Éxito!',
                        text: response.mensaje,
                        confirmButtonColor: '#1b2861'
                    }).then(() => {
                        cargarDatosNegocio();
                    });
                } else {
                    // si hubo error muestra el mensaje del servidor
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: response.mensaje,
                        confirmButtonColor: '#1b2861'
                    });
                }
            },
            error: function (xhr) {
                // oculta la pantalla de carga y muestra el error
                $.LoadingOverlay("hide");
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: xhr.responseJSON?.mensaje || 'Error al guardar los datos',
                    confirmButtonColor: '#1b2861'
                });
            }
        });
    }

    // carga los datos al iniciar la pagina
    cargarDatosNegocio();

    // formatea el nit mientras el usuario escribe (0000-000000-000-0)
    $("#txtNit").on('input', function () {
        let value = $(this).val().replace(/\D/g, '');
        if (value.length > 4) {
            value = value.substring(0, 4) + '-' + value.substring(4);
        }
        if (value.length > 11) {
            value = value.substring(0, 11) + '-' + value.substring(11, 12);
        }
        if (value.length > 13) {
            value = value.substring(0, 13) + '-' + value.substring(13, 14);
        }
        $(this).val(value);
    });

    // formatea el telefono mientras el usuario escribe (0000-0000)
    $("#txTelefono").on('input', function () {
        let value = $(this).val().replace(/\D/g, '');
        if (value.length > 4) {
            value = value.substring(0, 4) + '-' + value.substring(4, 8);
        }
        $(this).val(value);
    });
});