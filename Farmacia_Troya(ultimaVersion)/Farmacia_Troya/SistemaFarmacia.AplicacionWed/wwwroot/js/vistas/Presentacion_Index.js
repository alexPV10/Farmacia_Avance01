// Presentacion_Index.js
let tablaData;
let filaSeleccionada;

$(document).ready(function () {
    // Inicializar DataTable con estilo personalizado
    tablaData = $('#tbdata').DataTable({
        responsive: true,
        lengthChange: true, // ACTIVADO para mostrar el selector de filas
        ajax: {
            url: '/Presentaciones/Lista',
            type: 'GET',
            dataType: 'json'
        },
        columns: [
            { data: 'idPresentacion', visible: false, searchable: false },
            {
                data: 'tipoPresentacion',
                render: function (data) {
                    // Aplica la clase para negrita y color
                    return `<span class="td-bold">${data}</span>`;
                }
            },
            {
                defaultContent: `
                    <div class="text-center">
                        <button class="btn-edit-table btn-editar" title="Editar"><i class="fas fa-pencil-alt"></i></button>
                        <button class="btn-delete-table btn-eliminar" title="Eliminar"><i class="fas fa-trash-alt"></i></button>
                    </div>
                `,
                orderable: false,
                searchable: false,
                width: '120px'
            }
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json'
        },
        dom: 'Bfrtip',
        buttons: [
            {
                text: '<i class="fas fa-file-excel mr-1"></i> Exportar',
                extend: 'excelHtml5',
                title: 'Reporte Presentaciones',
                className: 'btn btn-sm btn-outline-success border-0'
            },
            {
                extend: 'pageLength',
                className: 'btn btn-sm btn-outline-secondary border-0',
                text: '<i class="fas fa-list"></i> Mostrar filas'
            }
        ],
        pageLength: 10,
        lengthMenu: [[5, 10, 25, 50, -1], [5, 10, 25, 50, "Todos"]]
    });
});

// Función para mostrar el modal (crear o editar)
function mostrarModal(modelo = { idPresentacion: 0, tipoPresentacion: '' }) {
    $('#txtId').val(modelo.idPresentacion);
    $('#txtDescripcion').val(modelo.tipoPresentacion);

    // Actualizar título del modal
    const titulo = modelo.idPresentacion === 0 ? 'Nueva Presentación' : 'Editar Presentación';
    $('#modalTitulo').text(titulo);

    $('#modalData').modal('show');
    setTimeout(() => $('#txtDescripcion').focus(), 400);
}

// Evento botón nuevo
$('#btnNuevo').click(function () {
    mostrarModal();
});

// Evento editar (botón en la tabla)
$('#tbdata tbody').on('click', '.btn-editar', function () {
    filaSeleccionada = $(this).closest('tr');
    if (filaSeleccionada.hasClass('child')) {
        filaSeleccionada = filaSeleccionada.prev(); // Si es fila responsive
    }
    const data = tablaData.row(filaSeleccionada).data();
    mostrarModal(data);
});

// Evento guardar (crear o actualizar)
$('#btnGuardar').click(function () {
    const descripcion = $('#txtDescripcion').val().trim();
    if (descripcion === '') {
        Swal.fire('Atención', 'Debe ingresar el nombre de la presentación', 'warning');
        return;
    }

    const modelo = {
        idPresentacion: parseInt($('#txtId').val()),
        tipoPresentacion: descripcion
    };

    const url = modelo.idPresentacion === 0 ? '/Presentaciones/Crear' : '/Presentaciones/Editar';
    const metodo = modelo.idPresentacion === 0 ? 'POST' : 'PUT';

    // Mostrar overlay de carga
    $('.modal-content').LoadingOverlay('show');

    fetch(url, {
        method: metodo,
        headers: { 'Content-Type': 'application/json; charset=utf-8' },
        body: JSON.stringify(modelo)
    })
        .then(response => response.json())
        .then(responseJson => {
            $('.modal-content').LoadingOverlay('hide');

            if (responseJson.estado) {
                if (modelo.idPresentacion === 0) {
                    // Agregar nueva fila a la tabla
                    tablaData.row.add(responseJson.objeto).draw(false);
                    Swal.fire('¡Éxito!', 'Presentación creada correctamente.', 'success');
                } else {
                    // Actualizar fila existente
                    tablaData.row(filaSeleccionada).data(responseJson.objeto).draw(false);
                    Swal.fire('¡Éxito!', 'Presentación actualizada correctamente.', 'success');
                }
                $('#modalData').modal('hide');
            } else {
                Swal.fire('Error', responseJson.mensaje, 'error');
            }
        })
        .catch(error => {
            $('.modal-content').LoadingOverlay('hide');
            Swal.fire('Error', 'Ocurrió un problema en la comunicación con el servidor.', 'error');
        });
});

// Evento eliminar (botón en la tabla)
$('#tbdata tbody').on('click', '.btn-eliminar', function () {
    let fila = $(this).closest('tr');
    if (fila.hasClass('child')) {
        fila = fila.prev();
    }
    const data = tablaData.row(fila).data();

    Swal.fire({
        title: '¿Eliminar registro?',
        text: `Se borrará la presentación: "${data.tipoPresentacion}"`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc2626',
        cancelButtonColor: '#64748b',
        confirmButtonText: 'Sí, borrar',
        cancelButtonText: 'Cancelar',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Presentaciones/Eliminar?idPresentacion=${data.idPresentacion}`, {
                method: 'DELETE'
            })
                .then(response => response.json())
                .then(responseJson => {
                    if (responseJson.estado) {
                        tablaData.row(fila).remove().draw();
                        Swal.fire('Borrado', 'El registro ha sido eliminado.', 'success');
                    } else {
                        Swal.fire('Error', responseJson.mensaje, 'error');
                    }
                })
                .catch(() => {
                    Swal.fire('Error', 'No se pudo eliminar el registro.', 'error');
                });
        }
    });
});