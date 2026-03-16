let tablaData;

$(document).ready(function () {
    cargarProductos();
    cargarProveedores();

    // Inicializar Tabla con estilo y dom para botones
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        ajax: {
            url: '/Compras/Lista',
            type: 'GET',
            dataSrc: 'data'
        },
        columnDefs: [
            { targets: 0, visible: false }
        ],
        columns: [
            { data: "idCompra" },
            {
                data: "nombreProducto",
                render: function (data) {
                    return `<span class="td-bold">${data}</span>`;
                }
            },
            {
                data: "nombreProveedor",
                render: function (data) {
                    return `<span class="td-bold">${data}</span>`;
                }
            },
            { data: "cantidadProductosCompra" },
            {
                data: "totalCompra",
                render: d => `$${parseFloat(d || 0).toFixed(2)}`
            },
            {
                data: "precio",
                render: d => `$${parseFloat(d || 0).toFixed(2)}`
            },
            { data: "loteProveedor" },
            { data: "loteInterno" },
            {
                data: "fechaHoraCompra",
                render: d => d ? d.replace("T", " ").substring(0, 16) : ""
            },
            {
                data: "fechaVencimiento",
                render: d => d ? d.split('T')[0] : ""
            },
            {
                defaultContent: `
                    <div class="acciones-container">
                        <button class="btn-editar" title="Editar"><i class="fas fa-pencil-alt"></i></button>
                        <button class="btn-eliminar" title="Eliminar"><i class="fas fa-trash-alt"></i></button>
                    </div>`,
                orderable: false,
                searchable: false,
                width: "120px"
            }
        ],
        dom: '<"d-flex justify-content-between align-items-center"<"d-flex gap-2"B><f>>rtip',
        buttons: [
            {
                extend: 'excelHtml5',
                text: '<i class="fas fa-file-excel mr-1"></i> Exportar',
                className: 'buttons-excel',
                exportOptions: { columns: [1, 2, 3, 4, 5, 6, 7, 8, 9] }
            },
            {
                extend: 'pageLength',
                text: '<i class="fas fa-list mr-1"></i> Mostrar filas',
                className: 'buttons-page-length'
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        },
        pageLength: 10,
        lengthMenu: [[5, 10, 25, 50, -1], [5, 10, 25, 50, "Todos"]]
    });
});

function cargarProductos() {
    fetch("/Producto/Lista").then(res => res.json()).then(res => {
        let combo = $("#cmbProducto");
        combo.empty().append('<option value="">Seleccionar producto...</option>');
        if (res.data) {
            res.data.forEach(item => {
                combo.append($("<option>").val(item.idProducto).text(`${item.nombreProducto} - ${item.nombrePresentacion}`));
            });
        }
    });
}

function cargarProveedores() {
    fetch("/Proveedores/Lista").then(res => res.json()).then(res => {
        let combo = $("#cmbProveedor");
        combo.empty().append('<option value="">Seleccionar proveedor...</option>');
        if (res.data) {
            res.data.forEach(item => {
                combo.append($("<option>").val(item.idProveedor).text(item.nombreProveedor || item.nombre));
            });
        }
    });
}

$("#btnNuevo").on("click", function () {
    $("#txtId").val(0);
    $("#formCompra")[0].reset();
    $("#modalTitulo").text("Nueva Compra");
    $("#modalData").modal("show");
    setTimeout(() => $("#cmbProducto").focus(), 450);
});

$(document).on("click", ".btn-editar", function () {
    let fila = $(this).closest("tr");
    if (fila.hasClass('child')) fila = fila.prev();
    let data = tablaData.row(fila).data();

    $("#txtId").val(data.idCompra);
    $("#cmbProducto").val(data.idProducto);
    $("#cmbProveedor").val(data.idProveedor);
    $("#txtCantidad").val(data.cantidadProductosCompra);
    $("#txtPrecioCompra").val(data.totalCompra);
    $("#txtPrecioVenta").val(data.precio);
    $("#txtLoteProveedor").val(data.loteProveedor);
    $("#txtLoteInterno").val(data.loteInterno);

    if (data.fechaVencimiento) $("#txtFechaVencimiento").val(data.fechaVencimiento.split('T')[0]);
    if (data.fechaHoraCompra) $("#txtFechaHoraCompra").val(data.fechaHoraCompra.split('.')[0]);

    $("#modalTitulo").text("Editar Compra");
    $("#modalData").modal("show");
});

$("#btnGuardar").on("click", function () {
    const modelo = {
        idCompra: parseInt($("#txtId").val()),
        idProducto: parseInt($("#cmbProducto").val()),
        idProveedor: parseInt($("#cmbProveedor").val()),
        cantidadProductosCompra: parseInt($("#txtCantidad").val()),
        totalCompra: parseFloat($("#txtPrecioCompra").val()) || 0,
        precio: parseFloat($("#txtPrecioVenta").val()) || 0,
        loteProveedor: $("#txtLoteProveedor").val(),
        loteInterno: $("#txtLoteInterno").val(),
        fechaVencimiento: $("#txtFechaVencimiento").val(),
        fechaHoraCompra: $("#txtFechaHoraCompra").val()
    };

    if (!modelo.idProducto || !modelo.idProveedor || !modelo.cantidadProductosCompra) {
        Swal.fire({ icon: 'warning', title: 'Atención', text: 'Complete los campos obligatorios' });
        return;
    }

    $('.modal-content').LoadingOverlay('show');
    const url = modelo.idCompra === 0 ? "/Compras/Crear" : "/Compras/Editar";
    const metodo = modelo.idCompra === 0 ? "POST" : "PUT";

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify(modelo)
    })
        .then(res => res.json())
        .then(resJson => {
            $('.modal-content').LoadingOverlay('hide');
            if (resJson.estado) {
                $("#modalData").modal("hide");
                tablaData.ajax.reload();
                Swal.fire({ icon: 'success', title: '¡Éxito!', text: 'Operación realizada', timer: 2000, showConfirmButton: false });
            } else {
                Swal.fire({ icon: 'error', title: 'Error', text: resJson.mensaje });
            }
        });
});

$(document).on("click", ".btn-eliminar", function () {
    let fila = $(this).closest("tr");
    if (fila.hasClass('child')) fila = fila.prev();
    let data = tablaData.row(fila).data();

    Swal.fire({
        title: '¿Eliminar compra?',
        text: `Se eliminará la compra de: ${data.nombreProducto}`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc2626',
        confirmButtonText: 'Sí, eliminar',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Compras/Eliminar?id=${data.idCompra}`, { method: "DELETE" })
                .then(res => res.json())
                .then(resJson => {
                    if (resJson.estado) {
                        tablaData.ajax.reload();
                        Swal.fire({ icon: 'success', title: 'Eliminado', timer: 2000, showConfirmButton: false });
                    }
                });
        }
    });
});