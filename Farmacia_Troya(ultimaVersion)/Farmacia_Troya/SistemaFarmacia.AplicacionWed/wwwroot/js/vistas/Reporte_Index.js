let tablaReporte;
let toastId = null;
let toastTimeout = null;

$(document).ready(function () {
    console.log("✅ Reporte de Ventas listo");

    // configuracion del toast para que solo muestre uno a la vez
    toastr.options = {
        "closeButton": false,
        "progressBar": false,
        "positionClass": "toast-top-right",
        "timeOut": "2500",
        "extendedTimeOut": "500",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut",
        "preventDuplicates": true,
        "newestOnTop": true,
        "tapToDismiss": true
    };

    // inicializa los campos de fecha con calendario
    $.datepicker.setDefaults($.datepicker.regional["es"]);

    // configuracion del calendario de fecha inicio
    $("#txtFechaInicio").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        maxDate: 0, // no permite fechas futuras
        onClose: function (selectedDate) {
            // al cerrar, la fecha fin no puede ser menor que la inicio
            $("#txtFechaFin").datepicker("option", "minDate", selectedDate);
        }
    }).datepicker("setDate", new Date(new Date().setDate(new Date().getDate() - 30))); // pone fecha hace 30 dias

    // configuracion del calendario de fecha fin
    $("#txtFechaFin").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        maxDate: 0,
        onClose: function (selectedDate) {
            // al cerrar, la fecha inicio no puede ser mayor que la fin
            $("#txtFechaInicio").datepicker("option", "maxDate", selectedDate);
        }
    }).datepicker("setDate", new Date()); // pone la fecha actual

    actualizarRangoFechas();

    // inicializa la tabla con datatable
    tablaReporte = $('#tbdata').DataTable({
        responsive: false,
        autoWidth: false,
        ordering: false,
        processing: false,
        paging: true,
        pageLength: 10,
        lengthMenu: [
            [5, 10, 25, 50, -1],
            [5, 10, 25, 50, "Todos"]
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json",
            lengthMenu: "Mostrar _MENU_ registros",
            info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
            infoEmpty: "Mostrando 0 a 0 de 0 registros",
            infoFiltered: "(filtrado de _MAX_ registros totales)",
            paginate: {
                first: "Primero",
                last: "Último",
                next: "Siguiente",
                previous: "Anterior"
            }
        },
        columns: [
            {
                data: "fechaRegistro",
                render: function (data) {
                    return data || 'N/A';
                }
            },
            {
                data: "numeroVenta",
                className: "numero-venta",
                render: function (data) {
                    return data || 'N/A';
                }
            },
            {
                data: "documentoCliente",
                render: function (data) {
                    return data || 'N/A';
                }
            },
            {
                data: "nombreCliente",
                render: function (data) {
                    return data ? data.toUpperCase() : 'CONSUMIDOR FINAL';
                }
            },
            {
                data: "subtotalVenta",
                className: "text-right",
                render: function (data) {
                    return '$ ' + (parseFloat(data) || 0).toFixed(2);
                }
            },
            {
                data: "ivaVenta",
                className: "text-right",
                render: function (data) {
                    return '$ ' + (parseFloat(data) || 0).toFixed(2);
                }
            },
            {
                data: "totalVenta",
                className: "text-right total-destacado",
                render: function (data) {
                    return '$ ' + (parseFloat(data) || 0).toFixed(2);
                }
            },
            {
                data: "producto",
                render: function (data) {
                    return data || 'N/A';
                }
            },
            {
                data: "cantidad",
                className: "text-center",
                render: function (data) {
                    return data || 0;
                }
            },
            {
                data: "precio",
                className: "text-right",
                render: function (data) {
                    return '$ ' + (parseFloat(data) || 0).toFixed(2);
                }
            },
            {
                data: "total",
                className: "text-right",
                render: function (data) {
                    return '$ ' + (parseFloat(data) || 0).toFixed(2);
                }
            }
        ],
        dom: "lrtip", // solo muestra length, search, info y paginacion
        drawCallback: function () {
            // cada vez que se dibuja la tabla ejecuta estas funciones
            calcularResumen();
            moverControles();
            configurarPaginacionPersonalizada();
            actualizarAtributoImpresion();
        }
    });

    // mueve los controles de datatable a los divs personalizados
    function moverControles() {
        $('.dataTables_length').detach().appendTo('#tbdata_length');
        $('.dataTables_info').detach().appendTo('#tbdata_info');
        $('.dataTables_paginate').detach().appendTo('#tbdata_paginate');
    }

    // configura la paginacion para que solo se vea anterior, numero actual y siguiente
    function configurarPaginacionPersonalizada() {
        // oculta los botones primero y ultimo
        $('.paginate_button.first, .paginate_button.last').hide();
        // oculta los numeros de pagina que no sean el actual
        $('.dataTables_paginate').find('.paginate_button:not(.previous):not(.next):not(.current)').hide();
    }

    // actualiza el atributo que guarda el rango de fechas para la impresion
    function actualizarAtributoImpresion() {
        const rango = $("#rangoFechas span").text();
        $("#tableWrapper").attr('data-rango', rango);
    }

    // muestra u oculta el loader de la tabla
    function showLoader(show) {
        if (show) {
            $('#tableLoader').addClass('active');
            $('#tableContainer').addClass('loading');
        } else {
            $('#tableLoader').removeClass('active');
            $('#tableContainer').removeClass('loading');
        }
    }

    // muestra un toast asegurando que solo haya uno
    function mostrarToast(tipo, mensaje, titulo = '') {
        // limpia el timeout anterior si existe
        if (toastTimeout) {
            clearTimeout(toastTimeout);
        }

        // limpia los toasts anteriores
        toastr.clear();

        // construye el mensaje con titulo si viene
        let msg = mensaje;
        if (titulo) {
            msg = `<span class="toast-title">${titulo}</span><span class="toast-message">${mensaje}</span>`;
        }

        // muestra el toast segun el tipo
        setTimeout(() => {
            switch (tipo) {
                case 'success':
                    toastr.success(msg);
                    break;
                case 'info':
                    toastr.info(msg);
                    break;
                case 'warning':
                    toastr.warning(msg);
                    break;
                case 'error':
                    toastr.error(msg);
                    break;
            }
        }, 50);

        // guarda referencia del timeout
        toastTimeout = setTimeout(() => {
            toastTimeout = null;
        }, 2500);
    }

    // exporta los datos a excel con formato profesional
    function exportarExcel() {
        // verifica si hay datos
        if (tablaReporte.data().count() === 0) {
            mostrarToast('warning', 'No hay datos para exportar', 'Atención');
            return;
        }

        try {
            const datos = tablaReporte.data().toArray();

            // crea el libro de excel
            const wb = XLSX.utils.book_new();
            const wsData = [];

            // agrega encabezados del reporte
            wsData.push(['REPORTE DE VENTAS - FARMACIA TROYA']);
            wsData.push([`Período: ${$("#rangoFechas span").text()}`]);
            wsData.push([]);
            wsData.push(['FECHA', 'N° VENTA', 'DOCUMENTO', 'CLIENTE', 'SUB TOTAL', 'IVA', 'TOTAL VENTA', 'PRODUCTO', 'CANTIDAD', 'PRECIO', 'TOTAL']);

            // agrega los datos fila por fila
            datos.forEach(item => {
                wsData.push([
                    item.fechaRegistro || 'N/A',
                    item.numeroVenta || 'N/A',
                    item.documentoCliente || 'N/A',
                    item.nombreCliente ? item.nombreCliente.toUpperCase() : 'CONSUMIDOR FINAL',
                    (parseFloat(item.subtotalVenta) || 0).toFixed(2),
                    (parseFloat(item.ivaVenta) || 0).toFixed(2),
                    (parseFloat(item.totalVenta) || 0).toFixed(2),
                    item.producto || 'N/A',
                    item.cantidad || 0,
                    (parseFloat(item.precio) || 0).toFixed(2),
                    (parseFloat(item.total) || 0).toFixed(2)
                ]);
            });

            // calcula totales para el resumen final
            let totalVentas = 0, totalProductos = 0;
            const transacciones = new Set();

            datos.forEach(item => {
                totalVentas += parseFloat(item.totalVenta) || 0;
                totalProductos += parseInt(item.cantidad) || 0;
                transacciones.add(item.numeroVenta);
            });

            // agrega el resumen al final
            wsData.push([]);
            wsData.push(['RESUMEN DE OPERACIONES']);
            wsData.push(['Total Ventas:', '', '', '', '', '', '', '', '', '', '$' + totalVentas.toFixed(2)]);
            wsData.push(['Productos Vendidos:', '', '', '', '', '', '', '', '', '', totalProductos]);
            wsData.push(['Transacciones:', '', '', '', '', '', '', '', '', '', transacciones.size]);

            // convierte los datos a hoja de excel
            const ws = XLSX.utils.aoa_to_sheet(wsData);

            // fusiona las celdas del titulo
            ws['!merges'] = [
                { s: { r: 0, c: 0 }, e: { r: 0, c: 10 } },
                { s: { r: 1, c: 0 }, e: { r: 1, c: 10 } }
            ];

            // define el ancho de las columnas
            ws['!cols'] = [
                { wch: 20 }, { wch: 10 }, { wch: 15 }, { wch: 30 },
                { wch: 12 }, { wch: 10 }, { wch: 12 }, { wch: 40 },
                { wch: 10 }, { wch: 12 }, { wch: 12 }
            ];

            // agrega la hoja al libro
            XLSX.utils.book_append_sheet(wb, ws, 'Reporte Ventas');

            // genera el nombre del archivo con la fecha actual
            const fecha = new Date().toISOString().split('T')[0];
            const nombreArchivo = `Reporte_Ventas_${fecha}.xlsx`;

            // descarga el archivo
            XLSX.writeFile(wb, nombreArchivo);

            mostrarToast('success', 'Excel exportado correctamente', '✅ Exportado');
        } catch (error) {
            console.error('Error:', error);
            mostrarToast('error', 'Error al exportar Excel', '❌ Error');
        }
    }

    // prepara la tabla para imprimir solo los datos
    function imprimir() {
        // verifica si hay datos
        if (tablaReporte.data().count() === 0) {
            mostrarToast('warning', 'No hay datos para imprimir', 'Atención');
            return;
        }

        // actualiza el rango antes de imprimir
        actualizarAtributoImpresion();

        // espera un momento para asegurar que se actualizo el atributo
        setTimeout(() => {
            // el css de impresion se encarga de ocultar todo lo que no sea la tabla
            window.print();
            mostrarToast('success', 'Enviando a impresora...', '🖨️ Imprimiendo');
        }, 100);
    }

    // muestra un selector personalizado para elegir cuantas filas mostrar
    function mostrarSelectorFilas() {
        // opciones disponibles
        const opciones = [5, 10, 25, 50, "Todos"];
        const opcionesHtml = opciones.map(op => {
            let valor = op === "Todos" ? -1 : op;
            let texto = op === "Todos" ? "Todos" : op + " registros";
            let selected = (tablaReporte.page.len() === valor) ? 'selected' : '';
            return `<option value="${valor}" ${selected}>${texto}</option>`;
        }).join('');

        // crea el cuadro de dialogo flotante
        const selector = $(`
            <div class="selector-filas-temp" style="
                position: fixed;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                background: white;
                padding: 25px;
                border-radius: 16px;
                box-shadow: 0 20px 40px rgba(0,0,0,0.2);
                z-index: 10000;
                min-width: 300px;
                border: 1px solid var(--border);
            ">
                <h4 style="margin: 0 0 15px 0; color: var(--brand-dark); font-weight: 700;">
                    <i class="fas fa-list"></i> Mostrar filas
                </h4>
                <select id="selectorFilasTemp" class="filter-control" style="margin-bottom: 15px;">
                    ${opcionesHtml}
                </select>
                <div style="display: flex; gap: 10px; justify-content: flex-end;">
                    <button class="btn btn-light" id="cancelarSelector" style="
                        padding: 8px 16px;
                        border: 1px solid var(--border);
                        border-radius: 8px;
                        background: white;
                        cursor: pointer;
                    ">Cancelar</button>
                    <button class="btn btn-save" id="aplicarSelector" style="
                        padding: 8px 16px;
                        background: var(--brand-gradient);
                        color: white;
                        border: none;
                        border-radius: 8px;
                        cursor: pointer;
                        font-weight: 600;
                    ">Aplicar</button>
                </div>
            </div>
        `);

        // fondo oscuro detras del selector
        const overlay = $(`
            <div class="selector-overlay" style="
                position: fixed;
                top: 0;
                left: 0;
                right: 0;
                bottom: 0;
                background: rgba(0,0,0,0.5);
                z-index: 9999;
            "></div>
        `);

        $('body').append(overlay).append(selector);

        // eventos para cerrar el selector
        $('#cancelarSelector, .selector-overlay').click(function () {
            selector.remove();
            overlay.remove();
        });

        // evento para aplicar el cambio de filas
        $('#aplicarSelector').click(function () {
            const valor = $('#selectorFilasTemp').val();
            let length = parseInt(valor);

            if (valor === '-1') {
                length = -1; // todos los registros
            }

            tablaReporte.page.len(length).draw();

            let mensaje = length === -1 ? 'Mostrando todos los registros' : `Mostrando ${length} registros por página`;
            mostrarToast('info', mensaje, '📋 Filas por página');

            selector.remove();
            overlay.remove();
        });
    }

    // carga el reporte desde el servidor segun las fechas seleccionadas
    function cargarReporte() {
        const fechaInicio = $("#txtFechaInicio").val();
        const fechaFin = $("#txtFechaFin").val();

        // valida que ambas fechas esten seleccionadas
        if (!fechaInicio || !fechaFin) {
            mostrarToast('warning', 'Debe seleccionar ambas fechas', 'Campos incompletos');
            return;
        }

        // convierte las fechas a objetos date para comparar
        const inicioParts = fechaInicio.split('/');
        const finParts = fechaFin.split('/');
        const fechaInicioDate = new Date(inicioParts[2], inicioParts[1] - 1, inicioParts[0]);
        const fechaFinDate = new Date(finParts[2], finParts[1] - 1, finParts[0]);

        // valida que la fecha inicio no sea mayor a la fecha fin
        if (fechaInicioDate > fechaFinDate) {
            mostrarToast('warning', 'La fecha de inicio debe ser menor o igual a la fecha fin', 'Rango inválido');
            return;
        }

        actualizarRangoFechas();
        showLoader(true);
        $("#btnBuscar").prop('disabled', true);

        // pide los datos al servidor
        $.ajax({
            url: '/Reporte/ObtenerReporteVentas',
            type: 'GET',
            data: {
                fechaInicio: fechaInicio,
                fechaFin: fechaFin
            },
            success: function (response) {
                showLoader(false);
                $("#btnBuscar").prop('disabled', false);

                tablaReporte.clear();

                if (response.data && response.data.length > 0) {
                    tablaReporte.rows.add(response.data);
                    mostrarToast('success', response.data.length + ' ventas encontradas', '✅ Reporte generado');
                    $("#resumenVentas").show();
                } else {
                    mostrarToast('info', 'No se encontraron ventas en el período seleccionado', '📊 Sin resultados');
                    $("#resumenVentas").hide();
                }

                tablaReporte.draw();
            },
            error: function (xhr, status, error) {
                showLoader(false);
                $("#btnBuscar").prop('disabled', false);
                console.error("Error:", error);
                mostrarToast('error', 'No se pudo cargar el reporte', '❌ Error');
                $("#resumenVentas").hide();
            }
        });
    }

    // calcula los totales del resumen basado en los datos de la tabla
    function calcularResumen() {
        const datos = tablaReporte.data().toArray();

        if (datos.length === 0) {
            $("#resumenVentas").hide();
            return;
        }

        let totalVentas = 0;
        let totalProductos = 0;
        let transacciones = new Set();

        datos.forEach(item => {
            totalVentas += parseFloat(item.totalVenta) || 0;
            totalProductos += parseInt(item.cantidad) || 0;
            transacciones.add(item.numeroVenta);
        });

        $("#totalVentas").text('$ ' + totalVentas.toFixed(2));
        $("#totalProductos").text(totalProductos);
        $("#totalTransacciones").text(transacciones.size);

        $("#resumenVentas").show();
    }

    // actualiza el texto que muestra el rango de fechas seleccionado
    function actualizarRangoFechas() {
        const inicio = $("#txtFechaInicio").val();
        const fin = $("#txtFechaFin").val();

        if (inicio && fin) {
            $("#rangoFechas span").text(inicio + ' - ' + fin);
            actualizarAtributoImpresion();
        }
    }

    // eventos de los botones
    $("#btnBuscar").click(cargarReporte);
    $("#btnExportarExcel").click(exportarExcel);
    $("#btnImprimir").click(imprimir);
    $("#btnMostrarFilas").click(mostrarSelectorFilas);

    // permite buscar con enter en los campos de fecha
    $("#txtFechaInicio, #txtFechaFin").keypress(function (e) {
        if (e.which === 13) {
            e.preventDefault();
            cargarReporte();
        }
    });

    // carga el reporte al iniciar la pagina
    cargarReporte();
});