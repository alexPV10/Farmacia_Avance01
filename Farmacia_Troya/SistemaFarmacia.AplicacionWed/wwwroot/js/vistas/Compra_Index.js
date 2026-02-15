let tablaData;

$(document).ready(function () {
    // 1. Inicializar Tabla
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        ajax: {
            url: '/Compras/Lista',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: "idCompra" },
            { data: "nombreProducto" },
            { data: "nombreProveedor" },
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
                    <button class="btn btn-primary btn-sm btn-editar mr-1"><i class="fas fa-pencil-alt"></i></button>
                    <button class="btn btn-danger btn-sm btn-eliminar"><i class="fas fa-trash-alt"></i></button>`,
                orderable: false,
                searchable: false,
                width: "80px"
            }
        ],
        language: { url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json" }
    });

    cargarProductos();
    cargarProveedores();
});

function cargarProductos() {
    fetch("/Producto/Lista").then(res => res.json()).then(res => {
        let combo = $("#cmbProducto");
        combo.empty().append('<option value="">Seleccionar...</option>');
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
        combo.empty().append('<option value="">Seleccionar...</option>');
        if (res.data) {
            res.data.forEach(item => {
                combo.append($("<option>").val(item.idProveedor).text(item.nombreProveedor || item.nombre));
            });
        }
    });
}

$("#btnNuevo").on("click", function () {
    $("#txtId").val(0);
    $("#cmbProducto").val("");
    $("#cmbProveedor").val("");
    $("#txtCantidad").val("");
    $("#txtPrecioCompra").val("");
    $("#txtPrecioVenta").val("");
    $("#txtLoteProveedor").val("");
    $("#txtLoteInterno").val("");
    $("#txtFechaVencimiento").val("");
    $(".modal-title").text("Nueva Compra");
    $("#modalData").modal("show");
});

$(document).on("click", ".btn-editar", function () {
    let data = tablaData.row($(this).closest("tr")).data();

    $("#txtId").val(data.idCompra);
    $("#cmbProducto").val(data.idProducto);
    $("#cmbProveedor").val(data.idProveedor);
    $("#txtCantidad").val(data.cantidadProductosCompra);
    $("#txtPrecioCompra").val(data.totalCompra); // Aquí va el total (ej: 18.00)
    $("#txtPrecioVenta").val(data.precio);       // Aquí va el unitario (ej: 0.15)
    $("#txtLoteProveedor").val(data.loteProveedor);
    $("#txtLoteInterno").val(data.loteInterno);

    if (data.fechaVencimiento) {
        $("#txtFechaVencimiento").val(data.fechaVencimiento.split('T')[0]);
    }

    $(".modal-title").text("Editar Compra");
    $("#modalData").modal("show");
});

$("#btnGuardar").on("click", function () {
    const modelo = {
        idCompra: parseInt($("#txtId").val()),
        idProducto: parseInt($("#cmbProducto").val()),
        idProveedor: parseInt($("#cmbProveedor").val()),
        cantidadProductosCompra: parseInt($("#txtCantidad").val()),
        totalCompra: parseFloat($("#txtPrecioCompra").val()) || 0, // El 18.00
        precio: parseFloat($("#txtPrecioVenta").val()) || 0,        // El 0.15
        loteProveedor: $("#txtLoteProveedor").val(),
        loteInterno: $("#txtLoteInterno").val(),
        fechaVencimiento: $("#txtFechaVencimiento").val()
    };

    if (!modelo.idProducto || !modelo.idProveedor || modelo.cantidadProductosCompra <= 0) {
        Swal.fire('Atención', 'Complete los campos obligatorios', 'warning');
        return;
    }

    const url = modelo.idCompra === 0 ? "/Compras/Crear" : "/Compras/Editar";
    const metodo = modelo.idCompra === 0 ? "POST" : "PUT";

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify(modelo)
    })
        .then(res => res.json())
        .then(res => {
            if (res.estado) {
                $("#modalData").modal("hide");
                tablaData.ajax.reload();
                Swal.fire('¡Éxito!', 'Los datos se guardaron correctamente', 'success');
            } else {
                Swal.fire('Error', res.mensaje, 'error');
            }
        });
});

$(document).on("click", ".btn-eliminar", function () {
    let data = tablaData.row($(this).closest("tr")).data();
    Swal.fire({
        title: '¿Desea eliminar?',
        text: `Producto: ${data.nombreProducto}`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Sí, eliminar'
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Compras/Eliminar?id=${data.idCompra}`, { method: "DELETE" })
                .then(res => res.json())
                .then(res => {
                    if (res.estado) {
                        tablaData.ajax.reload();
                        Swal.fire('Eliminado', 'La compra ha sido borrada', 'success');
                    }
                });
        }
    });
});


/*let tablaData;

$(document).ready(function () {
    cargarProductos();
    cargarProveedores();

    tablaData = $('#tbdata').DataTable({
        responsive: false,
        ajax: {
            url: '/Compras/Lista',
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: "idCompra" },
            { data: "nombreProducto" },
            { data: "nombreProveedor" },
            { data: "cantidadProductosCompra" },
            { data: "totalCompra", render: d => "$" + parseFloat(d || 0).toFixed(2) },
            { data: "precio", render: d => "$" + parseFloat(d || 0).toFixed(2) },
            { data: "loteProveedor" },
            { data: "loteInterno" },
            { data: "fechaHoraCompra", render: d => d ? d.replace("T", " ").substring(0, 16) : "" },
            { data: "fechaVencimiento", render: d => d ? d.split('T')[0] : "" },
            {
                defaultContent: `<button class="btn btn-primary btn-sm btn-editar mr-1"><i class="fas fa-pencil-alt"></i></button>
                                 <button class="btn btn-danger btn-sm btn-eliminar"><i class="fas fa-trash-alt"></i></button>`,
                orderable: false, searchable: false, width: "80px"
            }
        ],
        language: { url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json" }
    });
});

function cargarProductos() {
    fetch("/Producto/Lista").then(res => res.json()).then(res => {
        let combo = $("#cmbProducto");
        combo.empty().append('<option value="">Seleccionar...</option>');
        if (res.data) {
            res.data.forEach(item => {
                let texto = `${item.nombreProducto || ""} - ${item.nombrePresentacion || ""} - ${item.nombreMarca || ""}`;
                combo.append($("<option>").val(item.idProducto).text(texto));
            });
        }
    });
}

function cargarProveedores() {
    fetch("/Proveedores/Lista").then(res => res.json()).then(res => {
        let combo = $("#cmbProveedor");
        combo.empty().append('<option value="">Seleccionar...</option>');
        if (res.data) {
            res.data.forEach(item => {
                combo.append($("<option>").val(item.idProveedor).text(item.nombre || item.nombreProveedor));
            });
        }
    });
}

$(document).on("click", "#btnNuevo", function () {
    $("#txtId").val(0);
    $("#formCompra")[0].reset();
    $(".modal-title").text("Nueva Compra");
    $("#modalData").modal("show");
});

$(document).on("click", ".btn-editar", function () {
    let data = tablaData.row($(this).closest("tr")).data();
    $("#txtId").val(data.idCompra);
    $("#txtCantidad").val(data.cantidadProductosCompra);
    $("#txtPrecioCompra").val(data.totalCompra);
    $("#txtPrecioVenta").val(data.precio);
    $("#txtLoteProveedor").val(data.loteProveedor);
    $("#txtLoteInterno").val(data.loteInterno);
    if (data.fechaHoraCompra) $("#txtFechaHoraCompra").val(data.fechaHoraCompra.split('.')[0]);
    if (data.fechaVencimiento) $("#txtFechaVencimiento").val(data.fechaVencimiento.split('T')[0]);
    $("#cmbProducto").val(data.idProducto);
    $("#cmbProveedor").val(data.idProveedor);
    $(".modal-title").text("Editar Compra");
    $("#modalData").modal("show");
});

// MENSAJE DE ELIMINAR (CON DISEÑO)
$(document).on("click", ".btn-eliminar", function () {
    let data = tablaData.row($(this).closest("tr")).data();

    Swal.fire({
        title: '¿Estás seguro?',
        text: `Eliminarás la compra de: ${data.nombreProducto}`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sí, eliminar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Compras/Eliminar?id=${data.idCompra}`, { method: "DELETE" })
                .then(res => res.json())
                .then(res => {
                    if (res.estado) {
                        tablaData.ajax.reload();
                        Swal.fire({
                            icon: 'success',
                            title: '¡Eliminado!',
                            text: 'La compra fue eliminada correctamente',
                            timer: 2000,
                            showConfirmButton: false
                        });
                    } else {
                        Swal.fire('Error', res.mensaje, 'error');
                    }
                });
        }
    });
});

// MENSAJE DE GUARDAR (CON DISEÑO)
$("#btnGuardar").on("click", function () {
    const modelo = {
        IdCompra: parseInt($("#txtId").val()),
        IdProducto: parseInt($("#cmbProducto").val()),
        IdProveedor: parseInt($("#cmbProveedor").val()),
        CantidadProductosCompra: parseInt($("#txtCantidad").val()),
        TotalCompra: parseFloat($("#txtPrecioCompra").val()) || 0,
        Precio: parseFloat($("#txtPrecioVenta").val()) || 0,
        LoteProveedor: $("#txtLoteProveedor").val(),
        LoteInterno: $("#txtLoteInterno").val(),
        FechaVencimiento: $("#txtFechaVencimiento").val(),
        FechaHoraCompra: $("#txtFechaHoraCompra").val()
    };

    if (!modelo.IdProducto || !modelo.IdProveedor) {
        Swal.fire({
            icon: 'info',
            title: 'Atención',
            text: 'Debe seleccionar un Producto y un Proveedor'
        });
        return;
    }

    const url = modelo.IdCompra === 0 ? "/Compras/Crear" : "/Compras/Editar";
    const metodo = modelo.IdCompra === 0 ? "POST" : "PUT";

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify(modelo)
    })
        .then(res => res.json())
        .then(res => {
            if (res.estado) {
                $("#modalData").modal("hide");
                tablaData.ajax.reload();

                Swal.fire({
                    icon: 'success',
                    title: '¡Éxito!',
                    text: modelo.IdCompra === 0 ? 'Compra registrada correctamente' : 'Compra actualizada correctamente',
                    timer: 2000,
                    showConfirmButton: false
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: res.mensaje
                });
            }
        });
});
*/



/**
 * LOGICA DE CONTROL - MODULO COMPRAS:
 * Este script gestiona la interactividad de la página. Se encarga de:
 * 1. Cargar la tabla dinámicamente consultando al servidor via AJAX.
 * 2. Llenar los selectores (combos) de productos y proveedores.
 * 3. Enviar los datos del formulario al controlador (Crear/Editar) mediante peticiones Fetch.
 * 4. Gestionar las acciones de los botones Editar y Eliminar de cada fila.
 */