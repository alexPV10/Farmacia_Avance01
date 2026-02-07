let tablaProducto;
let filaSeleccionada;

$(document).ready(function () {

    // 1. CARGAR MARCAS
    fetch("/Marcas/Lista")
        .then(response => response.json())
        .then(responseJson => {
            if (responseJson.data.length > 0) {
                $("#cmbMarca").append($("<option>").val("").text("Seleccionar"));
                responseJson.data.forEach((item) => {
                    $("#cmbMarca").append($("<option>").val(item.idMarca).text(item.nombreMarca));
                });
            }
        });

    // 2. CARGAR PRESENTACIONES
    fetch("/Presentaciones/Lista")
        .then(response => response.json())
        .then(responseJson => {
            if (responseJson.data.length > 0) {
                $("#cmbPresentacion").append($("<option>").val("").text("Seleccionar"));
                responseJson.data.forEach((item) => {
                    $("#cmbPresentacion").append($("<option>").val(item.idPresentacion).text(item.tipoPresentacion));
                });
            }
        });

    // 3. INICIALIZAR DATATABLE
    tablaProducto = $("#tbdata").DataTable({
        responsive: true,
        ajax: {
            url: "/Producto/Lista",
            type: "GET",
            datatype: "json",
            dataSrc: "data"
        },
        columns: [
            { data: "nombreProducto" },
            { data: "descripcion" },
            { data: "ubicacion" },
            { data: "nombreMarca" },
            { data: "nombrePresentacion" },
            {
                data: "cantidad",
                render: function (data) {
                    let stock = data == null ? 0 : data;
                    return `<span class="badge ${stock > 0 ? "badge-success" : "badge-danger"}">${stock}</span>`;
                }
            },
            {
                data: "precio",
                render: function (data) {
                    // EVITA EL ERROR $NaN
                    let valor = (data == null || isNaN(data)) ? 0 : parseFloat(data);
                    return `$ ${valor.toFixed(2)}`;
                }
            },
            {
                defaultContent: `
                    <button class="btn btn-primary btn-sm btn-editar mr-1">
                        <i class="fas fa-pencil-alt"></i>
                    </button>
                    <button class="btn btn-danger btn-sm btn-eliminar">
                        <i class="fas fa-trash-alt"></i>
                    </button>`,
                orderable: false,
                searchable: false,
                width: "80px"
            }
        ],
        dom: "Bfrtip",
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: 'Reporte Productos',
                filename: 'Reporte_Productos',
                exportOptions: { columns: [0, 1, 2, 3, 4, 5, 6] }
            },
            'pageLength'
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        }
    });
});

// FUNCIONES DE MODAL Y GUARDADO
function mostrarModal(modelo = { idProducto: 0, nombreProducto: "", descripcion: "", ubicacion: "", idMarca: 0, idPresentacion: 0 }) {
    $("#txtId").val(modelo.idProducto);
    $("#txtNombreProducto").val(modelo.nombreProducto);
    $("#txtDescripcionProducto").val(modelo.descripcion);
    $("#txtUbicacion").val(modelo.ubicacion);
    $("#cmbMarca").val(modelo.idMarca == 0 ? "" : modelo.idMarca);
    $("#cmbPresentacion").val(modelo.idPresentacion == 0 ? "" : modelo.idPresentacion);

    $("#modalData").modal("show");
}

$("#btnNuevoProducto").click(function () { mostrarModal(); });

$("#tbdata tbody").on("click", ".btn-editar", function () {
    if ($(this).closest("tr").hasClass("child")) {
        filaSeleccionada = $(this).closest("tr").prev();
    } else {
        filaSeleccionada = $(this).closest("tr");
    }
    const data = tablaProducto.row(filaSeleccionada).data();
    mostrarModal(data);
});

$("#btnGuardar").click(function () {
    const modelo = {
        idProducto: parseInt($("#txtId").val()),
        nombreProducto: $("#txtNombreProducto").val(),
        descripcion: $("#txtDescripcionProducto").val(),
        ubicacion: $("#txtUbicacion").val(),
        idMarca: parseInt($("#cmbMarca").val()),
        idPresentacion: parseInt($("#cmbPresentacion").val())
    };

    if (modelo.nombreProducto == "" || isNaN(modelo.idMarca)) {
        alert("Complete los campos obligatorios");
        return;
    }

    const url = modelo.idProducto === 0 ? "/Producto/Crear" : "/Producto/Editar";

    fetch(url, {
        method: modelo.idProducto === 0 ? "POST" : "PUT",
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify(modelo)
    })
        .then(response => response.json())
        .then(responseJson => {
            if (responseJson.estado) {
                tablaProducto.ajax.reload();
                $("#modalData").modal("hide");
                alert("Guardado correctamente");
            } else {
                alert(responseJson.mensaje);
            }
        });
});

$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila = $(this).closest("tr").hasClass("child") ? $(this).closest("tr").prev() : $(this).closest("tr");
    const data = tablaProducto.row(fila).data();

    if (confirm(`¿Desea eliminar el producto "${data.nombreProducto}"?`)) {
        fetch(`/Producto/Eliminar?idProducto=${data.idProducto}`, { method: "DELETE" })
            .then(response => response.json())
            .then(responseJson => {
                if (responseJson.estado) {
                    tablaProducto.row(fila).remove().draw();
                } else {
                    alert("No se pudo eliminar: tiene movimientos asociados.");
                }
            });
    }
});