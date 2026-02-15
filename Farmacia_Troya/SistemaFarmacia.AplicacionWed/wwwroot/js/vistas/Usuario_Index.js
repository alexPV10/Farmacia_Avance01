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

    // 1. CARGAR CARGOS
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
            { "data": "nombreUsuario", "render": function (data) { return `<strong>${data}</strong>`; } },
            { "data": "apellidoUsuario" },
            { "data": "telefono" },
            { "data": "correo" },
            { "data": "idCargo", "visible": false },
            {
                "data": "nombreCargo",
                "render": function (data) {
                    // Badge estilizado como en tu diseño
                    return `<span class="role-tag ${data == 'Administrador' ? 'tag-admin' : 'tag-user'}">${data}</span>`;
                }
            },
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

// Lógica de previsualización (Deep Blue Style)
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

$("#btnGuardar").click(function () {
    const inputs = $("input.input-validar").serializeArray();
    const vacios = inputs.filter(i => i.value.trim() == "");

    if (vacios.length > 0) {
        toastr.warning(`El campo ${vacios[0].name} es obligatorio`);
        $(`input[name="${vacios[0].name}"]`).focus();
        return;
    }

    const modelo = {
        idUsuario: parseInt($("#txtId").val()),
        nombreUsuario: $("#txtNombre").val(),
        apellidoUsuario: $("#txtApellido").val(),
        telefono: $("#txtTelefono").val(),
        correo: $("#txtCorreo").val(),
        idCargo: $("#cboCargo").val(),
        fotoUrl: $("#txtFotoUrl").val()
    };

    const cargoNombre = $("#cboCargo option:selected").text();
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
            if (rJson.estado) {
                rJson.objeto.nombreCargo = cargoNombre;
                if (modelo.idUsuario === 0) {
                    tablaData.row.add(rJson.objeto).draw(false);
                    swal("¡Éxito!", `Usuario creado correctamente.`, "success");
                } else {
                    tablaData.row(filaSeleccionada).data(rJson.objeto).draw(false);
                    toastr.success("Usuario actualizado correctamente");
                }
                $("#modalData").modal("hide");
            } else {
                swal("Error", rJson.mensaje, "error");
            }
        });
});

// Eventos de botones de tabla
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
        text: `Esta acción no se puede deshacer para: ${data.nombreUsuario}`,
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
                        toastr.success("Usuario eliminado");
                    } else {
                        swal("Error", r.mensaje, "error");
                    }
                }
            });
        }
    });
});