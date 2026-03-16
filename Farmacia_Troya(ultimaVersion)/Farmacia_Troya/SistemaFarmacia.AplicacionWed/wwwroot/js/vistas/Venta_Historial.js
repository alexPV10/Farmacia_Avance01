$(document).ready(function () {
    console.log("✅ Historial de ventas iniciado");

    // inicializa los calendarios para seleccionar fechas
    $("#txtFechaInicio, #txtFechaFin").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true
    });

    // pone las fechas por defecto: desde hace un mes hasta hoy
    let hoy = new Date();
    let mesPasado = new Date();
    mesPasado.setMonth(mesPasado.getMonth() - 1);

    $("#txtFechaInicio").val($.datepicker.formatDate('dd/mm/yy', mesPasado));
    $("#txtFechaFin").val($.datepicker.formatDate('dd/mm/yy', hoy));

    // cuando cambia el tipo de busqueda, muestra el campo correspondiente
    $("#cboBuscarPor").change(function () {
        const valor = $(this).val();
        if (valor === "fecha") {
            $(".busqueda-fecha").show();
            $(".busqueda-venta").hide();
            $("#txtNumeroVenta").val("");
        } else {
            $(".busqueda-fecha").hide();
            $(".busqueda-venta").show();
        }
    });

    // carga el historial al iniciar
    obtenerHistorial();

    // evento del boton buscar
    $("#btnBuscar").click(obtenerHistorial);
});

// carga el historial de ventas segun los filtros seleccionados
function obtenerHistorial() {
    const buscarPor = $("#cboBuscarPor").val();
    const fechaInicio = $("#txtFechaInicio").val();
    const fechaFin = $("#txtFechaFin").val();
    const numeroVenta = $("#txtNumeroVenta").val();

    // muestra el spinner de carga
    $("#tbventa tbody").html(`
        <tr>
            <td colspan="6" class="text-center" style="padding: 40px;">
                <i class="fas fa-spinner fa-spin fa-2x" style="color: var(--brand-light);"></i>
                <p class="mt-2" style="color: var(--text-muted);">Buscando ventas...</p>
            </td>
        </tr>
    `);

    $.ajax({
        url: `/Venta/ObtenerHistorial?buscarPor=${buscarPor}&fechaInicio=${fechaInicio}&fechaFin=${fechaFin}&numeroVenta=${numeroVenta}`,
        type: "GET",
        success: function (response) {
            const tbody = $("#tbventa tbody");
            tbody.empty();

            if (response.data && response.data.length > 0) {
                response.data.forEach((item) => {
                    // prepara el nombre del cliente
                    let nombreCli = (item.nombreCliente && item.nombreCliente.trim() !== "")
                        ? item.nombreCliente.toUpperCase()
                        : "CONSUMIDOR FINAL";

                    // prepara el documento del cliente
                    let documentoCliente = item.documentoCliente || "N/A";
                    if (documentoCliente === "" || documentoCliente === null) {
                        documentoCliente = "N/A";
                    }

                    // asegura que el total sea positivo
                    let totalPositivo = Math.abs(parseFloat(item.total || 0));

                    // agrega la fila a la tabla
                    tbody.append(`
                        <tr>
                            <td>${item.fechaRegistro || "N/A"}</td>
                            <td>
                                <span class="badge badge-dark">${item.numeroVenta}</span>
                            </td>
                            <td>${documentoCliente}</td>
                            <td>${nombreCli}</td>
                            <td class="text-right total-venta">$ ${totalPositivo.toFixed(2)}</td>
                            <td class="text-center">
                                <button class="btn btn-primary btn-sm btn-ver-detalle" data-venta='${JSON.stringify(item).replace(/'/g, "&apos;")}'>
                                    <i class="fas fa-eye"></i> Detalle
                                </button>
                            </td>
                        </tr>
                    `);
                });

                // actualiza el contador de registros
                $("#totalRegistros span").text(response.data.length + " venta" + (response.data.length !== 1 ? 's' : ''));
            } else {
                // muestra mensaje cuando no hay ventas
                tbody.html(`
                    <tr>
                        <td colspan="6" class="text-center" style="padding: 60px;">
                            <i class="fas fa-inbox" style="font-size: 3rem; color: var(--border); margin-bottom: 15px;"></i>
                            <h6 style="color: var(--text-muted);">No se encontraron ventas</h6>
                            <p style="color: var(--text-muted); font-size: 0.85rem;">Intente con otros filtros de búsqueda</p>
                        </td>
                    </tr>
                `);
                $("#totalRegistros span").text("0 ventas");
            }
        },
        error: function () {
            // muestra mensaje de error
            $("#tbventa tbody").html(`
                <tr>
                    <td colspan="6" class="text-center text-danger" style="padding: 40px;">
                        <i class="fas fa-exclamation-triangle fa-2x mb-2"></i>
                        <p>Error al cargar los datos</p>
                    </td>
                </tr>
            `);
        }
    });
}

// muestra el detalle de una venta en el modal
$(document).on("click", ".btn-ver-detalle", function () {
    const d = $(this).data("venta");

    // muestra loading mientras carga
    Swal.fire({
        title: 'Cargando detalles...',
        text: 'Obteniendo información de la venta',
        allowOutsideClick: false,
        didOpen: () => {
            Swal.showLoading();
        }
    });

    // llena los datos basicos de la venta
    $("#txtFechaRegistro").val(d.fechaRegistro || "N/A");
    $("#txtNumVenta").val(d.numeroVenta || "N/A");

    // limpia el nombre del vendedor (quita parentesis si tiene)
    let nombreVendedor = d.quienHizoVenta || "N/A";
    nombreVendedor = nombreVendedor.replace(/\s*\(.*?\)\s*/g, '').trim();
    $("#txtUsuarioRegistro").val(nombreVendedor);

    // datos del cliente
    let documentoCliente = d.documentoCliente || "N/A";
    if (documentoCliente === "" || documentoCliente === null) {
        documentoCliente = "N/A";
    }

    $("#txtDocumentoCliente").val(documentoCliente);
    $("#txtNombreCliente").val(d.nombreCliente || "CONSUMIDOR FINAL");

    // calcula subtotal e iva (iva = 13%)
    let total = Math.abs(parseFloat(d.total || 0));
    let subtotal = total / 1.13;
    let iva = total - subtotal;

    $("#txtSubTotal").val('$ ' + subtotal.toFixed(2));
    $("#txtIGV").val('$ ' + iva.toFixed(2));
    $("#txtTotal").val('$ ' + total.toFixed(2));

    // forma de pago
    $("#txtFormaPago").val(d.formaPago || "EFECTIVO");

    // carga los productos de la venta
    $.get(`/Venta/DetalleVenta?idVenta=${d.numeroVenta}`, function (response) {
        Swal.close();

        const tbody = $("#tbProductos tbody");
        tbody.empty();

        if (response.data && response.data.length > 0) {
            response.data.forEach((p) => {
                let precio = Math.abs(parseFloat(p.precio || 0));
                let cantidad = parseInt(p.cantidad || 0);
                let totalProducto = Math.abs(parseFloat(p.total || 0));

                tbody.append(`
                    <tr>
                        <td>${p.producto || p.nombreProducto || 'N/A'}</td>
                        <td class="text-center">${cantidad}</td>
                        <td class="text-right">$ ${precio.toFixed(2)}</td>
                        <td class="text-right">$ ${totalProducto.toFixed(2)}</td>
                    </tr>
                `);
            });
        } else {
            tbody.append(`
                <tr>
                    <td colspan="4" class="text-center" style="padding: 30px;">
                        <i class="fas fa-box-open" style="font-size: 2rem; color: var(--border);"></i>
                        <p class="mt-2">No hay productos registrados</p>
                    </td>
                </tr>
            `);
        }

        $("#modalData").modal("show");
    }).fail(function () {
        Swal.close();
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'No se pudo cargar el detalle de la venta',
            confirmButtonColor: '#2daae1'
        });
    });
});

// imprime el ticket de la venta
$(document).on("click", "#btnImprimir", function () {
    // muestra loading mientras obtiene datos del negocio
    Swal.fire({
        title: 'Preparando ticket...',
        text: 'Obteniendo datos del negocio',
        allowOutsideClick: false,
        didOpen: () => {
            Swal.showLoading();
        }
    });

    // obtiene los datos del negocio
    $.ajax({
        url: "/Negocio/Obtener",
        type: "GET",
        success: function (negocio) {
            Swal.close();

            // recolecta datos de la venta actual
            const venta = {
                fecha: $("#txtFechaRegistro").val(),
                numero: $("#txtNumVenta").val(),
                vendedor: $("#txtUsuarioRegistro").val(),
                cliente: $("#txtNombreCliente").val().toUpperCase(),
                documento: $("#txtDocumentoCliente").val(),
                subtotal: $("#txtSubTotal").val().replace('$ ', ''),
                iva: $("#txtIGV").val().replace('$ ', ''),
                total: $("#txtTotal").val().replace('$ ', ''),
                formaPago: $("#txtFormaPago").val()
            };

            // recolecta los productos de la tabla
            let productos = [];
            let cantidadTotal = 0;

            $("#tbProductos tbody tr").each(function () {
                const nombre = $(this).find("td:eq(0)").text().trim();
                const cantidad = parseFloat($(this).find("td:eq(1)").text()) || 0;
                const precioTexto = $(this).find("td:eq(2)").text().replace('$', '').trim();
                const precio = parseFloat(precioTexto) || 0;
                const totalProducto = parseFloat($(this).find("td:eq(3)").text().replace('$', '').trim()) || 0;

                cantidadTotal += cantidad;

                productos.push({
                    nombre: nombre,
                    cantidad: cantidad,
                    precioUnitario: precio,
                    total: totalProducto
                });
            });

            // usa los totales de la venta
            const subtotalCalculado = parseFloat(venta.subtotal) || 0;
            const ivaCalculado = parseFloat(venta.iva) || 0;
            const totalCalculado = parseFloat(venta.total) || 0;
            const impuesto = 13;

            // valida que el negocio tenga datos completos
            const datosFaltantes = validarDatosNegocio(negocio);

            if (!datosFaltantes.completos) {
                // si faltan datos, advierte pero permite imprimir igual
                Swal.fire({
                    icon: 'warning',
                    title: 'Configuración pendiente',
                    html: `
                        <div style="text-align: left;">
                            <p>Faltan los siguientes datos del negocio:</p>
                            <ul style="color: #ef4444;">
                                ${datosFaltantes.lista.join('')}
                            </ul>
                            <p class="mt-3">Configure los datos en <strong>Administración → Negocio</strong>.</p>
                        </div>
                    `,
                    confirmButtonColor: '#1b2861',
                    confirmButtonText: 'Imprimir igual',
                    showCancelButton: true,
                    cancelButtonText: 'Cancelar'
                }).then((result) => {
                    if (result.isConfirmed) {
                        generarTicket(negocio, venta, productos, cantidadTotal, subtotalCalculado, ivaCalculado, totalCalculado, impuesto);
                    }
                });
            } else {
                // si todo esta completo, genera el ticket directamente
                generarTicket(negocio, venta, productos, cantidadTotal, subtotalCalculado, ivaCalculado, totalCalculado, impuesto);
            }
        },
        error: function () {
            Swal.close();
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'No se pudieron obtener los datos del negocio',
                confirmButtonColor: '#2daae1'
            });
        }
    });
});

// valida que el negocio tenga los campos minimos necesarios para el ticket
function validarDatosNegocio(negocio) {
    const camposRequeridos = [
        { nombre: 'nombreComercial', etiqueta: 'Nombre Comercial' },
        { nombre: 'nit', etiqueta: 'NIT' },
        { nombre: 'direccion', etiqueta: 'Dirección' },
        { nombre: 'telefono', etiqueta: 'Teléfono' }
    ];

    const faltantes = [];
    let completos = true;

    camposRequeridos.forEach(campo => {
        if (!negocio[campo.nombre] || negocio[campo.nombre].toString().trim() === '') {
            completos = false;
            faltantes.push(`<li style="margin-left: 20px;">❌ ${campo.etiqueta}</li>`);
        }
    });

    return {
        completos: completos,
        lista: faltantes.length > 0 ? faltantes : []
    };
}

// genera el html del ticket y lo envia a imprimir
function generarTicket(negocio, venta, productos, cantidadTotal, subtotal, iva, total, impuesto) {
    // construye el html de los productos
    let productosHtml = "";

    productos.forEach(p => {
        productosHtml += `
            <div style="margin-bottom: 8px; font-size: 11px;">
                <div style="display: flex; justify-content: space-between;">
                    <span>${p.cantidad} ${p.nombre}</span>
                    <span>$${p.total.toFixed(2)}</span>
                </div>
                <div style="display: flex; justify-content: space-between; padding-left: 10px; font-size: 10px; color: #555;">
                    <span>$${p.precioUnitario.toFixed(2)} x ${p.cantidad}</span>
                </div>
            </div>
        `;
    });

    // fecha y hora actual para el ticket
    const fecha = new Date();
    const fechaStr = `${fecha.getDate().toString().padStart(2, '0')}/${(fecha.getMonth() + 1).toString().padStart(2, '0')}/${fecha.getFullYear()} ${fecha.getHours() % 12 || 12}:${fecha.getMinutes().toString().padStart(2, '0')} ${fecha.getHours() >= 12 ? 'p.m.' : 'a.m.'}`;

    // crea un iframe oculto para imprimir
    const iframe = document.createElement('iframe');
    iframe.style.display = 'none';
    document.body.appendChild(iframe);

    const doc = iframe.contentWindow.document;
    doc.write(`
        <!DOCTYPE html>
        <html lang="es">
        <head>
            <meta charset="UTF-8">
            <title>Ticket - ${negocio.nombreComercial || 'Farmacia'}</title>
            <style>
                /* estilos en blanco y negro, sin recuadros */
                body {
                    font-family: 'Courier New', monospace;
                    margin: 0;
                    padding: 0;
                    background: #fff;
                    color: #000;
                }
                
                .ticket {
                    width: 280px;
                    margin: 0 auto;
                    padding: 15px;
                    background: white;
                }
                
                .center {
                    text-align: center;
                }
                
                hr {
                    border: none;
                    border-top: 1px dashed #000;
                    margin: 10px 0;
                }
                
                .header {
                    text-align: center;
                    margin-bottom: 10px;
                }
                
                .business-name {
                    font-weight: bold;
                    font-size: 14px;
                    text-transform: uppercase;
                    margin-bottom: 5px;
                }
                
                .business-info {
                    font-size: 10px;
                    line-height: 1.3;
                }
                
                .ticket-info {
                    font-size: 11px;
                    margin: 10px 0;
                }
                
                .ticket-info div {
                    display: flex;
                    justify-content: space-between;
                    margin: 3px 0;
                }
                
                .producto {
                    margin-bottom: 8px;
                    font-size: 11px;
                }
                
                .producto .sub {
                    display: flex;
                    justify-content: space-between;
                    padding-left: 10px;
                    font-size: 10px;
                    color: #555;
                }
                
                .totales {
                    margin-top: 10px;
                }
                
                .totales .linea {
                    display: flex;
                    justify-content: space-between;
                    margin: 3px 0;
                    font-size: 11px;
                }
                
                .totales .total {
                    font-weight: bold;
                    font-size: 13px;
                    margin-top: 5px;
                    padding-top: 5px;
                    border-top: 1px solid #000;
                }
                
                .footer {
                    text-align: center;
                    font-size: 10px;
                    margin-top: 15px;
                    padding-top: 10px;
                    border-top: 1px dashed #000;
                }
                
                .gracias {
                    font-weight: bold;
                    margin: 5px 0;
                }
            </style>
        </head>
        <body>
            <div class="ticket">
                <!-- datos del negocio -->
                <div class="header">
                    <div class="business-name">${negocio.nombreComercial || 'FARMACIA TROYA'}</div>
                    <div class="business-info">${negocio.razonSocial || ''}</div>
                    <div class="business-info">${negocio.direccion || ''}</div>
                    <div class="business-info">Tel: ${negocio.telefono || ''}</div>
                    <div class="business-info">NIT: ${negocio.nit || 'N/A'} ${negocio.nrc ? `| NRC: ${negocio.nrc}` : ''}</div>
                </div>

                <hr>

                <!-- info del ticket -->
                <div class="ticket-info">
                    <div>
                        <span>Ticket N°:</span>
                        <span>${venta.numero}</span>
                    </div>
                    <div>
                        <span>Fecha:</span>
                        <span>${venta.fecha}</span>
                    </div>
                    <div>
                        <span>Hora impresión:</span>
                        <span>${fechaStr}</span>
                    </div>
                    <div>
                        <span>Vendedor:</span>
                        <span>${venta.vendedor}</span>
                    </div>
                    <div>
                        <span>Cliente:</span>
                        <span>${venta.cliente}</span>
                    </div>
                </div>

                <hr>

                <!-- productos -->
                ${productosHtml}

                <hr>

                <!-- totales -->
                <div class="totales">
                    <div class="linea">
                        <span>SUBTOTAL</span>
                        <span>$${subtotal.toFixed(2)}</span>
                    </div>
                    <div class="linea">
                        <span>IVA (${impuesto}%)</span>
                        <span>$${iva.toFixed(2)}</span>
                    </div>
                    <div class="linea total">
                        <span>TOTAL</span>
                        <span>$${total.toFixed(2)}</span>
                    </div>
                </div>

                <div class="ticket-info" style="margin-top: 10px;">
                    <div>
                        <span>Forma de Pago:</span>
                        <span>${venta.formaPago}</span>
                    </div>
                </div>

                <hr>

                <!-- pie del ticket -->
                <div class="footer">
                    <div class="gracias">¡GRACIAS POR SU COMPRA!</div>
                    <div>No olvide revisar sus medicamentos</div>
                    <div style="margin-top: 8px;">
                        ${negocio.nombreComercial || 'Farmacia Troya'} - Cuidando tu salud
                    </div>
                    <div style="margin-top: 5px; font-size: 8px;">
                        Conserve este comprobante para cualquier cambio
                    </div>
                </div>
            </div>
        </body>
        </html>
    `);
    doc.close();

    // imprime y luego elimina el iframe
    setTimeout(() => {
        iframe.contentWindow.focus();
        iframe.contentWindow.print();
        setTimeout(() => {
            document.body.removeChild(iframe);
        }, 500);
    }, 500);
}

// exporta el historial a excel (formato csv)
function exportarAExcel() {
    const table = document.getElementById('tbventa');
    if (!table) return;

    const filas = [];
    const encabezados = [];

    // obtiene los encabezados sin la columna de accion
    $(table).find('thead th').each(function (index) {
        if (index < 5) {
            encabezados.push($(this).text().trim());
        }
    });
    filas.push(encabezados.join(','));

    // obtiene los datos fila por fila
    $(table).find('tbody tr').each(function () {
        const fila = [];
        $(this).find('td').each(function (index) {
            if (index < 5) {
                let texto = $(this).text().trim().replace(/,/g, ';');
                texto = texto.replace('$', '').trim();
                fila.push(texto);
            }
        });
        if (fila.length > 0) {
            filas.push(fila.join(','));
        }
    });

    // crea y descarga el archivo csv
    const csvContent = filas.join('\n');
    const blob = new Blob(["\uFEFF" + csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement("a");
    const url = URL.createObjectURL(blob);
    link.setAttribute("href", url);
    link.setAttribute("download", `historial_ventas_${new Date().toISOString().slice(0, 10)}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);

    // mensaje de confirmacion
    Swal.fire({
        icon: 'success',
        title: 'Exportado',
        text: 'Archivo CSV generado correctamente',
        showConfirmButton: false,
        timer: 1500
    });
}