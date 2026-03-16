const MODELO_BASE = {
    idProveedor: 0,
    nombreProveedor: "",
    telefonoProveedor: ""
};

let tablaData;
let filaSeleccionada;

$(document).ready(function () {
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        lengthChange: true,
        ajax: {
            url: '/Proveedores/Lista',
            type: 'GET',
            dataType: 'json',
            dataSrc: 'data'
        },
        columns: [
            { data: "idProveedor", visible: false, searchable: false },
            {
                data: "nombreProveedor",
                render: function (data) {
                    return `<span class="td-bold">${data}</span>`;
                }
            },
            { data: "telefonoProveedor" },
            {
                // ✅ CLASES CORREGIDAS: Sin "btn" de Bootstrap, igual que Presentaciones
                defaultContent: `
                    <div class="text-center">
                        <button class="btn-edit-table btn-editar" title="Editar">
                            <i class="fas fa-pencil-alt"></i>
                        </button>
                        <button class="btn-delete-table btn-eliminar" title="Eliminar">
                            <i class="fas fa-trash-alt"></i>
                        </button>
                    </div>`,
                orderable: false,
                searchable: false,
                width: "120px"
            }
        ],
        order: [[0, "desc"]],
        dom: "Bfrtip",
        buttons: [
            {
                text: '<i class="fas fa-file-excel mr-1"></i> Exportar',
                extend: 'excelHtml5',
                title: 'Reporte Proveedores',
                filename: 'Reporte Proveedores',
                // ✅ CLASES DE BOOTSTRAP (igual que Presentaciones)
                className: 'btn btn-sm btn-outline-success border-0',
                exportOptions: { columns: [1, 2] }
            },
            {
                extend: 'pageLength',
                // ✅ CLASES DE BOOTSTRAP (igual que Presentaciones)
                className: 'btn btn-sm btn-outline-secondary border-0',
                text: '<i class="fas fa-list"></i> Mostrar filas'
            }
        ],
        pageLength: 10,
        lengthMenu: [[5, 10, 25, 50, -1], [5, 10, 25, 50, "Todos"]],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        }
    });
});

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idProveedor);
    $("#txtNombre").val(modelo.nombreProveedor);
    $("#txtTelefono").val(modelo.telefonoProveedor);
    const titulo = modelo.idProveedor === 0 ? 'Nuevo Proveedor' : 'Editar Proveedor';
    $("#modalTitulo").text(titulo);
    $("#modalData").modal("show");
    setTimeout(() => $("#txtNombre").focus(), 400);
}

$("#btnNuevo").on('click', function () {
    mostrarModal();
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

$("#btnGuardar").on('click', function () {
    if ($("#txtNombre").val().trim() === "") {
        Swal.fire('Atención', 'Debe ingresar el nombre del proveedor', 'warning');
        return;
    }
    if ($("#txtTelefono").val().trim() === "") {
        Swal.fire('Atención', 'Debe ingresar el teléfono del proveedor', 'warning');
        return;
    }

    const modelo = {
        idProveedor: parseInt($("#txtId").val()),
        nombreProveedor: $("#txtNombre").val().trim(),
        telefonoProveedor: $("#txtTelefono").val().trim()
    };

    const url = modelo.idProveedor === 0 ? '/Proveedores/Crear' : '/Proveedores/Editar';
    const metodo = modelo.idProveedor === 0 ? 'POST' : 'PUT';

    $('.modal-content').LoadingOverlay('show');

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(modelo)
    })
        .then(response => response.json())
        .then(responseJson => {
            $('.modal-content').LoadingOverlay('hide');
            if (responseJson.estado) {
                if (modelo.idProveedor === 0) {
                    tablaData.row.add(responseJson.objeto).draw(false);
                    Swal.fire('¡Éxito!', 'Proveedor creado correctamente.', 'success');
                } else {
                    tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                    Swal.fire('¡Éxito!', 'Proveedor actualizado correctamente.', 'success');
                }
                $("#modalData").modal('hide');
            } else {
                Swal.fire('Error', responseJson.mensaje, 'error');
            }
        })
        .catch(() => {
            $('.modal-content').LoadingOverlay('hide');
            Swal.fire('Error', 'Problema con el servidor.', 'error');
        });
});

$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila = $(this).closest("tr").hasClass("child") ? $(this).closest("tr").prev() : $(this).closest("tr");
    const data = tablaData.row(fila).data();

    Swal.fire({
        title: '¿Eliminar proveedor?',
        text: `Se borrará: "${data.nombreProveedor}"`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc2626',
        confirmButtonText: 'Sí, eliminar',
        cancelButtonText: 'Cancelar',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Proveedores/Eliminar?idProveedor=${data.idProveedor}`, { method: 'DELETE' })
                .then(response => response.json())
                .then(responseJson => {
                    if (responseJson.estado) {
                        tablaData.row(fila).remove().draw();
                        Swal.fire('¡Eliminado!', 'El proveedor ha sido eliminado.', 'success');
                    } else {
                        Swal.fire('Error', responseJson.mensaje, 'error');
                    }
                });
        }
    });
});