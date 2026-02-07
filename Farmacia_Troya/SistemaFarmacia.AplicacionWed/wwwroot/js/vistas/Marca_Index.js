const MODELO_BASE = {
    idMarca: 0,
    nombreMarca: "",
};

let tablaData;
let filaSeleccionada; // Definida globalmente para que Editar funcione

$(document).ready(function () {

    tablaData = $('#tbdata').DataTable({
        responsive: true,
        ajax: {
            url: '/Marcas/Lista',
            type: 'GET',
            datatype: 'json',
            dataSrc: 'data' // CORREGIDO: "S" mayúscula
        },
        columns: [
            { data: "idMarca", visible: false, searchable: false },
            { data: "nombreMarca" },
            {
                defaultContent: `
                    <button class="btn btn-primary btn-editar btn-sm mr-2">
                        <i class="fas fa-pencil-alt"></i>
                    </button>
                    <button class="btn btn-danger btn-eliminar btn-sm">
                        <i class="fas fa-trash-alt"></i>
                    </button>`,
                orderable: false,
                searchable: false,
                width: "80px"
            }
        ],
        order: [[0, "desc"]],
        dom: "Bfrtip",
        buttons: [
            {
                text: 'Exportar Excel',
                extend: 'excelHtml5',
                title: 'Reporte Marcas',
                filename: 'Reporte_Marcas',
                exportOptions: { columns: [1] }
            },
            'pageLength'
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json"
        }
    });
});

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idMarca);
    $("#txtDescripcion").val(modelo.nombreMarca);
    $("#modalData").modal("show");
}

$("#btnNuevo").on('click', function () {
    mostrarModal();
});

$('#btnGuardar').click(function () {
    if ($("#txtDescripcion").val().trim() == "") {
        toastr.warning("Debe completar el campo", "Atención");
        $("#txtDescripcion").focus();
        return;
    }

    const modelo = {
        idMarca: parseInt($("#txtId").val()),
        nombreMarca: $("#txtDescripcion").val().trim()
    };

    $("#modalData").find("div.modal-content").LoadingOverlay("show");

    const url = modelo.idMarca == 0 ? "/Marcas/Crear" : "/Marcas/Editar";
    const metodo = modelo.idMarca == 0 ? "POST" : "PUT";

    fetch(url, {
        method: metodo,
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify(modelo)
    })
        .then(response => {
            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            return response.ok ? response.json() : Promise.reject(response);
        })
        .then(responseJson => {
            if (responseJson.estado) {
                if (modelo.idMarca == 0) {
                    tablaData.row.add(responseJson.objeto).draw(false);
                } else {
                    tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                }
                $("#modalData").modal("hide");
                swal("¡Listo!", "Operación exitosa", "success");
            } else {
                swal("Error", responseJson.mensaje, "error");
            }
        })
        .catch(error => {
            $("#modalData").find("div.modal-content").LoadingOverlay("hide");
            swal("Error", "No se pudo procesar la solicitud", "error");
        });
});

// BOTON EDITAR
$("#tbdata tbody").on("click", ".btn-editar", function () {
    if ($(this).closest("tr").hasClass("child")) {
        filaSeleccionada = $(this).closest("tr").prev();
    } else {
        filaSeleccionada = $(this).closest("tr");
    }
    const data = tablaData.row(filaSeleccionada).data();
    mostrarModal(data);
});

// BOTON ELIMINAR
$("#tbdata tbody").on("click", ".btn-eliminar", function () {
    let fila;
    if ($(this).closest("tr").hasClass("child")) {
        fila = $(this).closest("tr").prev();
    } else {
        fila = $(this).closest("tr");
    }

    const data = tablaData.row(fila).data();

    swal({
        title: "¿Estás seguro?",
        text: `Eliminar Marca "${data.nombreMarca}"`,
        type: "warning",
        showCancelButton: true,
        confirmButtonClass: "btn-danger",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "No, cancelar",
        closeOnConfirm: false
    }, function (respuesta) {
        if (respuesta) {
            $(".showSweetAlert").LoadingOverlay("show");

            fetch(`/Marcas/Eliminar?idMarca=${data.idMarca}`, { method: "DELETE" })
                .then(response => response.json())
                .then(responseJson => {
                    $(".showSweetAlert").LoadingOverlay("hide");
                    if (responseJson.estado) {
                        tablaData.row(fila).remove().draw();
                        swal("¡Listo!", "La Marca fue eliminada", "success");
                    } else {
                        swal("Error", responseJson.mensaje, "error");
                    }
                });
        }
    });
});