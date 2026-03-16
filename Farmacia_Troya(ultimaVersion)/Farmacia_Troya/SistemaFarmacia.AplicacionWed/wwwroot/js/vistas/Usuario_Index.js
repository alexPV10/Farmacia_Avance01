const MODELO_BASE = {
    idUsuario: 0,
    nombreUsuario: "",
    apellidoUsuario: "",
    telefono: "",
    correo: "",
    idCargo: 0,
    fotoUrl: ""
};

let tablaData;
let filaSeleccionada;

toastr.options = {
    "positionClass": "toast-top-right",
    "closeButton": true,
    "progressBar": true,
    "timeOut": "3000"
};

$(document).ready(function () {
    // Cargar cargos
    fetch("/Usuario/ListaCargo")
        .then(response => response.json())
        .then(dataJson => {
            if (dataJson.data.length > 0) {
                $("#cboCargo").empty().append('<option value="" disabled selected>Seleccione una opción</option>');
                dataJson.data.forEach((item) => {
                    $("#cboCargo").append($("<option>").val(item.idCargo).text(item.cargo));
                });
            }
        });

    // Inicializar DataTable
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        "ajax": {
            "url": '/Usuario/Lista',
            "type": "GET",
            "datatype": "json",
            "dataSrc": "data"
        },
        "columns": [
            { "data": "nombreUsuario", "render": function (data) { return `<strong>${data}</strong>`; } },
            { "data": "apellidoUsuario" },
            { "data": "telefono" },
            { "data": "correo" },
            { "data": "idCargo", "visible": false },
            { "data": "nombreCargo" },
            {
                "defaultContent": `
                    <div class="text-center">
                        <button class="btn-edit-table btn-editar" title="Editar"><i class="fas fa-pencil-alt"></i></button>
                        <button class="btn-delete-table btn-eliminar" title="Eliminar"><i class="fas fa-trash-alt"></i></button>
                    </div>`,
                "orderable": false,
                "searchable": false,
                "width": "100px"
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: '<i class="fas fa-file-excel mr-1"></i> Exportar',
                extend: 'excelHtml5',
                className: 'btn btn-sm btn-outline-success border-0',
                title: 'Reporte de Usuarios',
                exportOptions: { columns: [0, 1, 2, 3, 5] }
            },
            {
                extend: 'pageLength',
                className: 'btn btn-sm btn-outline-secondary border-0'
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        }
    });
});

function previsualizarImagen(url) {
    const $img = $("#imgUsuario");
    const defaultImg = "https://cdn-icons-png.flaticon.com/512/149/149071.png";

    if (!url || url.trim().length < 10) {
        $img.attr('src', defaultImg);
        return;
    }

    const tempImg = new Image();
    tempImg.onload = () => $img.attr('src', url).fadeIn();
    tempImg.onerror = () => $img.attr('src', defaultImg);
    tempImg.src = url;
}

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idUsuario);
    $("#txtNombre").val(modelo.nombreUsuario);
    $("#txtApellido").val(modelo.apellidoUsuario);
    $("#txtTelefono").val(modelo.telefono);
    $("#txtCorreo").val(modelo.correo);
    $("#txtFotoUrl").val(modelo.fotoUrl);
    $("#cboCargo").val(modelo.idCargo == 0 ? "" : modelo.idCargo);
    previsualizarImagen(modelo.fotoUrl);
    $("#modalData").modal("show");
}

$("#txtFotoUrl").on("input", function () {
    previsualizarImagen($(this).val().trim());
});

$("#btnNuevoUsuario").click(() => mostrarModal());

// ⚡ Función para mostrar la contraseña temporal
function mostrarModalContrasena(correo, contrasena) {
    // Eliminar si existe
    $("#modalContrasenaTemp").remove();

    const modalHtml = `
        <div class="modal fade" id="modalContrasenaTemp" tabindex="-1" role="dialog" data-backdrop="static">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header" style="background: linear-gradient(135deg, #1b2861, #2daae1);">
                        <h5 class="modal-title text-white"><i class="fas fa-key"></i> Credenciales de Acceso</h5>
                        <button type="button" class="close text-white" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body text-center p-4">
                        <div class="mb-4"><i class="fas fa-check-circle" style="font-size: 4rem; color: #28a745;"></i></div>
                        <h4 class="mb-3">¡Usuario creado exitosamente!</h4>
                        <div class="alert alert-info text-left" style="background: #f0f7ff; border-left: 4px solid #2daae1;">
                            <p class="mb-2"><strong><i class="fas fa-envelope"></i> Correo:</strong> <span class="font-weight-bold">${correo}</span></p>
                            <p class="mb-1"><strong><i class="fas fa-lock"></i> Contraseña temporal:</strong></p>
                            <div class="input-group mb-2">
                                <input type="text" class="form-control" id="lblContrasenaTemp" value="${contrasena}" readonly 
                                    style="font-family: monospace; font-size: 1.2em; background: white; border: 2px solid #2daae1; font-weight: bold;">
                                <div class="input-group-append">
                                    <button class="btn btn-primary" type="button" id="btnCopiarContrasena" 
                                        style="background: #1b2861; border-color: #1b2861;"><i class="fas fa-copy"></i> Copiar</button>
                                </div>
                            </div>
                        </div>
                        <div class="alert alert-warning small text-left" style="background: #fff3cd; color: #856404;">
                            <i class="fas fa-exclamation-triangle"></i> <strong>Importante:</strong> El usuario deberá cambiar esta contraseña al iniciar sesión.
                            Guarda estas credenciales en un lugar seguro.
                        </div>
                    </div>
                    <div class="modal-footer" style="background: #f8fafc;">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                        <button type="button" class="btn btn-success" id="btnCopiarYCerrar"><i class="fas fa-check"></i> Copiar y Cerrar</button>
                    </div>
                </div>
            </div>
        </div>
    `;

    $('body').append(modalHtml);

    // Eventos de copiar
    $("#btnCopiarContrasena, #btnCopiarYCerrar").off('click').on('click', function () {
        $("#lblContrasenaTemp").select();
        document.execCommand('copy');
        toastr.success('¡Contraseña copiada al portapapeles!');
        if ($(this).attr('id') === 'btnCopiarYCerrar') {
            $("#modalContrasenaTemp").modal('hide');
        }
    });

    // Limpiar al cerrar
    $('#modalContrasenaTemp').on('hidden.bs.modal', function () {
        $(this).remove();
    });

    $("#modalContrasenaTemp").modal("show");
}

// ⚡ Guardar (Crear o Editar) - VERSIÓN CORREGIDA
// ⚡ Guardar (Crear o Editar) - VERSIÓN CORREGIDA
$("#btnGuardar").click(function () {
    // Validaciones básicas
    const inputs = $("input.input-validar");
    let campoVacio = null;
    inputs.each(function () {
        if ($(this).val().trim() === "") {
            campoVacio = $(this);
            return false;
        }
    });

    if (campoVacio) {
        toastr.warning(`El campo ${campoVacio.attr('name')} es obligatorio`);
        campoVacio.focus();
        return;
    }

    if (!$("#cboCargo").val()) {
        toastr.warning("Debe seleccionar un cargo");
        $("#cboCargo").focus();
        return;
    }

    const modelo = {
        idUsuario: parseInt($("#txtId").val()),
        nombreUsuario: $("#txtNombre").val().trim(),
        apellidoUsuario: $("#txtApellido").val().trim(),
        telefono: $("#txtTelefono").val().trim(),
        correo: $("#txtCorreo").val().trim(),
        idCargo: parseInt($("#cboCargo").val()),
        fotoUrl: $("#txtFotoUrl").val().trim() || null
    };

    const $btn = $(this);
    const originalText = $btn.html();
    $btn.html('<i class="fas fa-spinner fa-spin"></i> Procesando...').prop("disabled", true);

    const url = modelo.idUsuario === 0 ? "/Usuario/Crear" : "/Usuario/Editar";
    const metodo = modelo.idUsuario === 0 ? "POST" : "PUT";

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(modelo)
    })
        .then(r => r.json())
        .then(rJson => {
            $btn.html(originalText).prop("disabled", false);

            console.log("Respuesta del servidor:", rJson);

            if (rJson.estado) {
                if (modelo.idUsuario === 0) {
                    // Intenta obtener la contraseña temporal de cualquiera de las dos fuentes
                    const contrasenaTemp = rJson.contrasenaTemporal || rJson.objeto?.contrasenaTemporal;
                    if (contrasenaTemp) {
                        tablaData.row.add(rJson.objeto).draw(false);
                        mostrarModalContrasena(rJson.objeto.correo || modelo.correo, contrasenaTemp);
                        $("#modalData").modal("hide");
                    } else {
                        console.error("No se recibió contraseña temporal", rJson);
                        swal("Error", "No se pudo obtener la contraseña temporal", "error");
                    }
                } else {
                    // Edición
                    const objetoRespuesta = rJson.objeto || rJson.data || rJson;
                    if (filaSeleccionada && objetoRespuesta) {
                        tablaData.row(filaSeleccionada).data(objetoRespuesta).draw(false);
                    }
                    toastr.success("Usuario actualizado correctamente");
                    $("#modalData").modal("hide");
                }
            } else {
                swal("Error", rJson.mensaje || "Ocurrió un error", "error");
            }
        })
        .catch(error => {
            $btn.html(originalText).prop("disabled", false);
            console.error("Error de conexión:", error);
            swal("Error de conexión", error.toString(), "error");
        });
});

// Eventos de tabla
$("#tbdata tbody").on("click", ".btn-editar", function () {
    filaSeleccionada = $(this).closest("tr").hasClass("child") ? $(this).closest("tr").prev() : $(this).closest("tr");
    const data = tablaData.row(filaSeleccionada).data();
    mostrarModal(data);
});

$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila = $(this).closest("tr");
    if (fila.hasClass("child")) fila = fila.prev();
    const data = tablaData.row(fila).data();

    swal({
        title: "¿Eliminar Usuario?",
        text: `Esta acción no se puede deshacer para: ${data.nombreUsuario} ${data.apellidoUsuario}`,
        icon: "warning",
        buttons: ["Cancelar", "Sí, eliminar"],
        dangerMode: true,
    }).then((ok) => {
        if (ok) {
            $.ajax({
                url: `/Usuario/Eliminar?idUsuario=${data.idUsuario}`,
                type: "DELETE",
                success: function (r) {
                    if (r.estado) {
                        tablaData.row(fila).remove().draw();
                        toastr.success("Usuario eliminado correctamente");
                    } else {
                        swal("Error", r.mensaje || "No se pudo eliminar", "error");
                    }
                },
                error: function () {
                    swal("Error", "Error de conexión", "error");
                }
            });
        }
    });
});