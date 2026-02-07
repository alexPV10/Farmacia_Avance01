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

$(document).ready(function () {

    // 1. CARGAR CARGOS
    fetch("/Usuario/ListaCargo")
        .then(response => response.json())
        .then(dataJson => {
            if (dataJson.data.length > 0) {
                $("#cboCargo").empty();
                $("#cboCargo").append('<option value="">Seleccione un cargo</option>');
                dataJson.data.forEach((item) => {
                    $("#cboCargo").append(
                        $("<option>").val(item.idCargo).text(item.cargo)
                    )
                });
            }
        });

    // 2. INICIALIZAR DATATABLE
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        "ajax": {
            "url": '/Usuario/Lista',
            "type": "GET",
            "datatype": "json",
            "dataSrc": "data"
        },
        "columns": [
            { "data": "nombreUsuario" },
            { "data": "apellidoUsuario" },
            { "data": "telefono" },
            { "data": "correo" },
            { "data": "idCargo", "visible": false },
            { "data": "nombreCargo" },
            {
                "defaultContent": '<button class="btn btn-primary btn-editar btn-sm mr-2"><i class="fas fa-pencil-alt"></i></button>' +
                    '<button class="btn btn-danger btn-eliminar btn-sm"><i class="fas fa-trash-alt"></i></button>',
                "orderable": false,
                "searchable": false,
                "width": "80px"
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: '',
                filename: 'Reporte Usuarios',
                exportOptions: { columns: [0, 1, 2, 3, 5] }
            }, 'pageLength'
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        }
    });
});

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idUsuario);
    $("#txtNombre").val(modelo.nombreUsuario);
    $("#txtApellido").val(modelo.apellidoUsuario);
    $("#txtTelefono").val(modelo.telefono);
    $("#txtCorreo").val(modelo.correo);
    $("#txtFotoUrl").val(modelo.fotoUrl);
    $("#cboCargo").val(modelo.idCargo == 0 ? "" : modelo.idCargo);

    $("#imgUsuario").attr("src", modelo.fotoUrl ? modelo.fotoUrl : 'https://cdn-icons-png.flaticon.com/512/149/149071.png');

    $("#modalData").modal("show");
}

$("#txtFotoUrl").on("input", function () {
    let url = $(this).val().trim();
    $("#imgUsuario").attr("src", url ? url : 'https://cdn-icons-png.flaticon.com/512/149/149071.png');
});

$("#btnNuevoUsuario").click(function () {
    mostrarModal();
});

$("#btnGuardar").click(function () {

    const inputs = $("input.input-validar").serializeArray();
    const inputs_sin_valor = inputs.filter((item) => item.value.trim() == "")

    if (inputs_sin_valor.length > 0) {
        const mensaje = `Debe completar el campo: "${inputs_sin_valor[0].name}"`;
        toastr.warning("", mensaje)
        $(`input[name="${inputs_sin_valor[0].name}"]`).focus()
        return;
    }

    const modelo = structuredClone(MODELO_BASE);
    modelo["idUsuario"] = parseInt($("#txtId").val());
    modelo["nombreUsuario"] = $("#txtNombre").val();
    modelo["apellidoUsuario"] = $("#txtApellido").val();
    modelo["telefono"] = $("#txtTelefono").val();
    modelo["correo"] = $("#txtCorreo").val();
    modelo["idCargo"] = $("#cboCargo").val();
    modelo["fotoUrl"] = $("#txtFotoUrl").val();

    const nombreCargoSeleccionado = $("#cboCargo option:selected").text();

    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    if (modelo.idUsuario == 0) {
        // CREAR USUARIO
        fetch("/Usuario/Crear", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(modelo)
        })
            .then(response => response.json())
            .then(responseJson => {
                $("#modalData").find("div.modal-content").LoadingOverlay("hide");
                if (responseJson.estado) {
                    responseJson.objeto.nombreCargo = nombreCargoSeleccionado;
                    tablaData.row.add(responseJson.objeto).draw(false);
                    $("#modalData").modal("hide");

                    // LÓGICA DE CONTRASEÑA:
                    // Si tu C# devuelve la clave plana en 'claveSinHash' u 'objeto.contrasena'
                    const passwordMostrable = responseJson.objeto.contrasena || "Revisar correo";

                    swal({
                        title: "Usuario Creado",
                        text: `La contraseña generada es: ${passwordMostrable}\n\n(Por seguridad, no se volverá a mostrar)`,
                        icon: "success",
                        button: "Copiar y Cerrar"
                    });

                } else {
                    swal("Error", responseJson.mensaje, "error");
                }
            });
    } else {
        // EDITAR USUARIO
        fetch("/Usuario/Editar", {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(modelo)
        })
            .then(response => response.json())
            .then(responseJson => {
                $("#modalData").find("div.modal-content").LoadingOverlay("hide");
                if (responseJson.estado) {
                    responseJson.objeto.nombreCargo = nombreCargoSeleccionado;
                    tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                    filaSeleccionada = null;
                    $("#modalData").modal("hide");
                    swal("Listo!", "El usuario fue modificado correctamente", "success");
                } else {
                    swal("Error", responseJson.mensaje, "error");
                }
            });
    }
});

$("#tbdata tbody").on("click", ".btn-editar", function () {
    if ($(this).closest("tr").hasClass("child")) {
        filaSeleccionada = $(this).closest("tr").prev();
    } else {
        filaSeleccionada = $(this).closest("tr");
    }
    const data = tablaData.row(filaSeleccionada).data();
    mostrarModal(data);
});

$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila = $(this).closest("tr");
    if (fila.hasClass("child")) fila = fila.prev();

    const data = tablaData.row(fila).data();

    swal({
        title: "¿Estás seguro de eliminar?",
        text: `Eliminar usuario "${data.nombreUsuario}"`,
        type: "warning",
        showCancelButton: true,
        confirmButtonClass: "btn-danger",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "No, cancelar",
        closeOnConfirm: false
    }, function (respuesta) {
        if (respuesta) {
            $.ajax({
                url: `/Usuario/Eliminar?idUsuario=${data.idUsuario}`,
                type: "DELETE",
                success: function (response) {
                    if (response.estado) {
                        tablaData.row(fila).remove().draw();
                        swal("Listo!", "El usuario fue eliminado", "success");
                    } else {
                        swal("Lo sentimos", response.mensaje, "error");
                    }
                }
            });
        }
    });
});