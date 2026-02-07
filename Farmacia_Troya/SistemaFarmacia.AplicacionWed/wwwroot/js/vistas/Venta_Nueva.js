let productosVenta = [];

$(document).ready(function () {
    // BUSCADOR DE PRODUCTOS (Select2 o similar)
    $("#txtBuscarProducto").autocomplete({
        source: function (request, response) {
            fetch(`/Venta/ObtenerProductos?busqueda=${request.term}`)
                .then(res => res.json())
                .then(data => {
                    response(data.map(item => ({
                        label: item.nombreProducto,
                        value: item.nombreProducto,
                        idProducto: item.idProducto,
                        precio: item.precio,
                        stock: item.cantidad
                    })));
                });
        },
        select: function (event, ui) {
            agregarProductoATabla(ui.item);
            $(this).val("");
            return false;
        }
    });
});

function agregarProductoATabla(data) {
    if (data.stock <= 0) {
        alert("No hay stock disponible");
        return;
    }

    // Lógica para agregar al array productosVenta y refrescar el HTML de la tabla
    // ... (aquí calculas subtotal e IGV)
    actualizarTotales();
}

$("#btnTerminarVenta").click(function () {
    const venta = {
        Cliente: $("#txtNombreCliente").val() || "Público General",
        IdFormPago: parseInt($("#cboFormaPago").val()),
        IdUsuario: 1, // ID temporal
        TotalVenta: parseFloat($("#txtTotal").val()),
        Productos: productosVenta // Array con {IdProducto, Cantidad, IdPrecioProducto}
    };

    fetch("/Venta/RegistrarVenta", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(venta)
    })
        .then(res => res.json())
        .then(res => {
            if (res.estado) {
                alert("Venta registrada con éxito");
                location.reload();
            } else {
                alert("Error: " + res.mensaje);
            }
        });
});