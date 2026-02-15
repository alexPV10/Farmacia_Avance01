$(document).ready(function () {
    console.log("✅ Venta_Nueva.js cargado correctamente");

    let productosVenta = []; // Array para almacenar productos

    // ============================================
    // 1. CARGAR FORMAS DE PAGO
    // ============================================
    function cargarFormasPago() {
        $.ajax({
            url: "/Venta/ListaFormasPago",
            type: "GET",
            success: function (data) {
                console.log("Formas de pago cargadas:", data);

                const combo = $("#cboFormaPago");
                combo.empty().append('<option value="">Seleccionar Forma de Pago</option>');

                if (data && Array.isArray(data)) {
                    data.forEach(item => {
                        combo.append($("<option>")
                            .val(item.idFormPago || item.id || 0)
                            .text(item.nombre || "Sin nombre"));
                    });
                }
            },
            error: function () {
                console.warn("No se pudieron cargar formas de pago, usando opciones por defecto");
                $("#cboFormaPago").html(`
                    <option value="">Seleccionar Forma de Pago</option>
                    <option value="1">EFECTIVO</option>
                    <option value="2">TARJETA</option>
                    <option value="3">TRANSFERENCIA</option>
                `);
            }
        });
    }

    // ============================================
    // 2. CONFIGURAR SELECT2 PARA BUSCAR PRODUCTOS
    // ============================================
    $('#cboBuscarProducto').select2({
        ajax: {
            url: "/Producto/ObtenerProductos",
            dataType: 'json',
            delay: 250,
            data: function (params) {
                return { busqueda: params.term || "" };
            },
            processResults: function (data) {
                if (!data || !Array.isArray(data)) {
                    return { results: [] };
                }

                const resultados = data.map(item => ({
                    id: item.id || item.IdProducto || 0,
                    text: item.text || item.NombreProducto || "Sin nombre",
                    precio: item.precio || item.Precio || 0,
                    stock: item.stock || item.Cantidad || 0
                }));

                return { results: resultados };
            }
        },
        placeholder: 'Buscar producto por nombre...',
        minimumInputLength: 1,
        width: '100%',
        language: {
            noResults: function () { return "No se encontraron productos"; },
            searching: function () { return "Buscando..."; }
        }
    });

    // ============================================
    // 3. EVENTO AL SELECCIONAR PRODUCTO
    // ============================================
    $('#cboBuscarProducto').on('select2:select', function (e) {
        const producto = e.params.data;
        console.log("Producto seleccionado:", producto);

        // Verificar stock mínimo
        if (producto.stock <= 0) {
            Swal.fire('Sin Stock', 'Este producto no tiene stock disponible', 'warning');
            $(this).val(null).trigger('change');
            return;
        }

        // Verificar si ya está en la lista
        if (productosVenta.some(p => p.id === producto.id)) {
            Swal.fire('Atención', 'Este producto ya está en la lista', 'warning');
            $(this).val(null).trigger('change');
            return;
        }

        // Agregar a la tabla
        agregarProductoATabla(producto);
        $(this).val(null).trigger('change');
    });

    // ============================================
    // 4. AGREGAR PRODUCTO A LA TABLA
    // ============================================
    function agregarProductoATabla(producto) {
        const idTabla = productosVenta.length + 1;
        const item = {
            id: producto.id,
            idTabla: idTabla,
            nombre: producto.text,
            precioUnitario: parseFloat(producto.precio),
            cantidad: 1,
            stockDisponible: producto.stock || 999
        };

        productosVenta.push(item);

        // Agregar fila a la tabla
        const fila = `
            <tr data-id="${item.id}" data-idtabla="${idTabla}">
                <td class="text-center">
                    <button class="btn btn-danger btn-sm btn-eliminar-producto" title="Eliminar">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
                <td>${item.nombre}</td>
                <td class="text-center">
                    <input type="number" class="form-control form-control-sm txt-cantidad" 
                           value="${item.cantidad}" min="1" max="${item.stockDisponible}"
                           style="width: 80px;" data-id="${idTabla}">
                </td>
                <td class="text-right precio-unitario">$${item.precioUnitario.toFixed(2)}</td>
                <td class="text-right total-producto">$${(item.precioUnitario * item.cantidad).toFixed(2)}</td>
            </tr>`;

        $("#tbProducto tbody").append(fila);
        calcularTotales();

        // Mostrar/ocultar mensaje de "sin productos"
        actualizarEstadoTabla();
    }

    // ============================================
    // 5. ELIMINAR PRODUCTO DE LA TABLA
    // ============================================
    $(document).on('click', '.btn-eliminar-producto', function () {
        const fila = $(this).closest('tr');
        const idTabla = parseInt(fila.data('idtabla'));

        // Eliminar del array
        productosVenta = productosVenta.filter(p => p.idTabla !== idTabla);

        // Eliminar fila
        fila.remove();
        calcularTotales();
        actualizarEstadoTabla();
    });

    // ============================================
    // 6. ACTUALIZAR CANTIDAD
    // ============================================
    $(document).on('change', '.txt-cantidad', function () {
        const idTabla = parseInt($(this).data('id'));
        let nuevaCantidad = parseInt($(this).val()) || 1;

        // Validar mínimo
        if (nuevaCantidad < 1) {
            $(this).val(1);
            nuevaCantidad = 1;
        }

        // Actualizar en array
        const producto = productosVenta.find(p => p.idTabla === idTabla);
        if (producto) {
            // Validar stock
            if (nuevaCantidad > producto.stockDisponible) {
                Swal.fire('Stock Insuficiente', `Stock disponible: ${producto.stockDisponible} unidades`, 'warning');
                $(this).val(producto.cantidad);
                return;
            }

            producto.cantidad = nuevaCantidad;

            // Actualizar total en tabla
            const fila = $(this).closest('tr');
            const precio = producto.precioUnitario;
            const total = precio * nuevaCantidad;

            fila.find('.total-producto').text('$' + total.toFixed(2));
            calcularTotales();
        }
    });

    // ============================================
    // 7. CALCULAR TOTALES CON IVA 13% INCLUIDO
    // ============================================
    function calcularTotales() {
        let subtotalConIva = 0;

        productosVenta.forEach(producto => {
            subtotalConIva += producto.precioUnitario * producto.cantidad;
        });

        // El precio unitario ya incluye IVA 13%
        // Cálculo: Precio con IVA / 1.13 = Precio sin IVA
        const subtotalSinIva = subtotalConIva / 1.13;
        const iva = subtotalConIva - subtotalSinIva;
        const total = subtotalConIva;

        // Actualizar etiquetas
        $("#lblSubTotal").text('$' + subtotalSinIva.toFixed(2));
        $("#lblIGV").text('$' + iva.toFixed(2));
        $("#lblTotal").text('$' + total.toFixed(2));

        // Guardar valores para el envío
        window.subtotalVenta = subtotalSinIva;
        window.ivaVenta = iva;
        window.totalVenta = total;
    }

    // ============================================
    // 8. ACTUALIZAR ESTADO DE LA TABLA
    // ============================================
    function actualizarEstadoTabla() {
        const cantidad = productosVenta.length;
        $('#contadorProductos').text(cantidad + ' producto' + (cantidad !== 1 ? 's' : ''));

        if (cantidad === 0) {
            $('#sinProductos').show();
            $("#tbProducto").hide();
        } else {
            $('#sinProductos').hide();
            $("#tbProducto").show();
        }
    }

    // ============================================
    // 9. OBTENER USUARIO LOGEADO DEL SERVIDOR
    // ============================================
    function obtenerUsuarioLogueado() {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: "/Venta/ObtenerUsuarioActual",
                type: "GET",
                success: function (usuario) {
                    resolve(usuario);
                },
                error: function () {
                    // Si falla, usar Elena Brito por defecto (ID: 2)
                    resolve({ id: 2, nombre: "Elena Brito" });
                }
            });
        });
    }

    // ============================================
    // 10. FUNCIÓN PARA OBTENER EL PRECIO ACTUAL DE UN PRODUCTO
    // ============================================
    async function obtenerPrecioProducto(idProducto) {
        try {
            const response = await fetch(`/Producto/ObtenerPrecioActual?idProducto=${idProducto}`);
            if (response.ok) {
                const data = await response.json();
                console.log(`Precio obtenido para producto ${idProducto}:`, data);
                return data;
            }
            return { idPrecioProducto: 0, precio: 0 };
        } catch (error) {
            console.error(`Error obteniendo precio para producto ${idProducto}:`, error);
            return { idPrecioProducto: 0, precio: 0 };
        }
    }

    // ============================================
    // 11. TERMINAR VENTA - CORREGIDO COMPLETAMENTE
    // ============================================
    $("#btnTerminarVenta").click(async function () { // Cambiado a async
        // Validaciones
        if (productosVenta.length === 0) {
            Swal.fire('Atención', 'Debe agregar al menos un producto', 'warning');
            return;
        }

        const formaPago = $("#cboFormaPago").val();
        if (!formaPago) {
            Swal.fire('Atención', 'Seleccionar una forma de pago', 'warning');
            return;
        }

        // Obtener datos del cliente
        const nombreCliente = $("#txtNombreCliente").val() || "CONSUMIDOR FINAL";
        const documentoCliente = $("#txtDocumentoCliente").val() || "";

        // Combinar nombre con documento: "Nombre (Documento)"
        const clienteConDocumento = documentoCliente
            ? `${nombreCliente} (${documentoCliente})`
            : nombreCliente;

        // Obtener totales
        const subtotal = window.subtotalVenta || 0;
        const iva = window.ivaVenta || 0;
        const total = window.totalVenta || 0;

        // Calcular cantidad total de productos
        const cantidadTotal = productosVenta.reduce((sum, p) => sum + p.cantidad, 0);

        // Mostrar loading
        Swal.fire({
            title: 'Preparando venta...',
            text: 'Obteniendo información de precios',
            allowOutsideClick: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });

        try {
            // Obtener usuario logueado
            const usuario = await obtenerUsuarioLogueado();

            // Obtener el IdPrecioProducto ACTUAL para cada producto
            const productosConPrecio = [];
            for (const producto of productosVenta) {
                const precioInfo = await obtenerPrecioProducto(producto.id);
                productosConPrecio.push({
                    IdProducto: producto.id,
                    Cantidad: producto.cantidad,
                    Precio: producto.precioUnitario,
                    IdPrecioProducto: precioInfo.idPrecioProducto || 0
                });
            }

            Swal.close();

            // Preparar datos - ¡AHORA CON IdPrecioProducto REAL!
            const ventaData = {
                Cliente: clienteConDocumento,
                IdFormPago: parseInt(formaPago),
                IdUsuario: usuario.id,
                TotalVenta: total,
                Productos: productosConPrecio
            };

            console.log("=== DATOS ENVIADOS AL SERVIDOR ===", ventaData);

            // Mostrar confirmación
            const result = await Swal.fire({
                title: '¿Confirmar Venta?',
                html: `
                    <div class="text-left">
                        <p><strong>Cliente:</strong> ${nombreCliente}</p>
                        ${documentoCliente ? `<p><strong>Documento:</strong> ${documentoCliente}</p>` : ''}
                        <p><strong>Vendedor:</strong> ${usuario.nombre}</p>
                        <p><strong>Forma de Pago:</strong> ${$("#cboFormaPago option:selected").text()}</p>
                        <p><strong>Cantidad Productos:</strong> ${cantidadTotal}</p>
                        <p><strong>Subtotal:</strong> $${subtotal.toFixed(2)}</p>
                        <p><strong>IVA (13%):</strong> $${iva.toFixed(2)}</p>
                        <p><strong>Total:</strong> $${total.toFixed(2)}</p>
                    </div>
                `,
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#28a745',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Sí, registrar venta',
                cancelButtonText: 'Cancelar',
                showLoaderOnConfirm: true,
                preConfirm: async () => {
                    const response = await fetch("/Venta/Registrar", {
                        method: "POST",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify(ventaData)
                    });

                    if (!response.ok) throw new Error(`HTTP ${response.status}`);
                    return await response.json();
                }
            });

            if (result.isConfirmed) {
                const data = result.value;

                if (data.status) {
                    await Swal.fire({
                        title: '¡Venta Exitosa!',
                        html: `
                            <div class="text-left">
                                <p><strong>Número de Venta:</strong> ${data.objeto?.idVenta || '000'}</p>
                                <p><strong>Cliente:</strong> ${nombreCliente}</p>
                                ${documentoCliente ? `<p><strong>Documento:</strong> ${documentoCliente}</p>` : ''}
                                <p><strong>Vendedor:</strong> ${usuario.nombre}</p>
                                <p><strong>Cantidad Productos:</strong> ${cantidadTotal}</p>
                                <p><strong>Total:</strong> $${total.toFixed(2)}</p>
                                <p><strong>Fecha:</strong> ${new Date().toLocaleString()}</p>
                            </div>
                        `,
                        icon: 'success',
                        confirmButtonText: 'Aceptar',
                        showCancelButton: true,
                        cancelButtonText: 'Imprimir Ticket'
                    }).then((printResult) => {
                        if (printResult.isDismissed) {
                            imprimirTicket(data.objeto, clienteConDocumento, usuario.nombre, productosVenta, total, subtotal, iva);
                        }
                        limpiarFormulario();
                    });
                } else {
                    Swal.fire('Error', data.mensaje || 'Error al registrar la venta', 'error');
                }
            }
        } catch (error) {
            Swal.close();
            console.error("Error:", error);
            Swal.fire('Error', 'No se pudo registrar la venta: ' + error.message, 'error');
        }
    });

    // ============================================
    // 12. FUNCIÓN PARA IMPRIMIR TICKET
    // ============================================
    function imprimirTicket(datosVenta, cliente, vendedor, productos, total, subtotal, iva) {
        let productosHtml = "";

        productos.forEach(p => {
            const totalProducto = p.precioUnitario * p.cantidad;
            productosHtml += `
                <div class="item-row">
                    <span>${p.cantidad}x ${p.nombre}</span>
                    <span>$ ${totalProducto.toFixed(2)}</span>
                </div>
                <div style="font-size: 0.8em; color: #666; margin-bottom: 5px; margin-left: 10px;">
                    (Precio Unitario: $${p.precioUnitario.toFixed(2)})
                </div>`;
        });

        const iframe = document.createElement('iframe');
        iframe.style.display = 'none';
        document.body.appendChild(iframe);

        const doc = iframe.contentWindow.document;
        doc.write(`
            <html>
            <head>
                <style>
                    @page { margin: 0; size: auto; }
                    body { 
                        font-family: 'Courier New', monospace; 
                        color: #000; 
                        padding: 0; 
                        margin: 0; 
                        width: 100%;
                        font-size: 12px;
                    }
                    .ticket { 
                        width: 280px; 
                        margin: 0 auto; 
                        padding: 10px; 
                    }
                    .header { text-align: center; margin-bottom: 10px; border-bottom: 2px dashed #000; padding-bottom: 10px; }
                    .logo { font-weight: bold; font-size: 16px; }
                    .subtitle { font-size: 10px; margin-top: 2px; }
                    .info { font-size: 10px; line-height: 1.3; }
                    .divider { border-top: 1px dashed #000; margin: 8px 0; }
                    .item-row { display: flex; justify-content: space-between; font-size: 11px; margin-bottom: 3px; }
                    .totals { margin-top: 10px; border-top: 2px dashed #000; padding-top: 8px; }
                    .total-pagar { font-size: 13px; font-weight: bold; margin-top: 5px; }
                    .footer { text-align: center; font-size: 9px; margin-top: 15px; color: #666; }
                    * { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
                </style>
            </head>
            <body>
                <div class="ticket">
                    <div class="header">
                        <div class="logo">FARMACIA TROYA</div>
                        <div class="subtitle">CUIDANDO TU SALUD</div>
                        <div class="info" style="margin-top:5px;">
                            Droguería y Farmacia Troya S.A.<br>
                            Barrio La Trinidad, Ave. San Juan<br>
                            NRC: 98765-4 | NIT: 0614-201124-101-0
                        </div>
                    </div>
                    <div class="divider"></div>
                    <div class="info">
                        <strong>Fecha:</strong> ${new Date().toLocaleString()}<br>
                        <strong>Venta No:</strong> ${datosVenta?.idVenta || '000'}<br>
                        <strong>Atendido por:</strong> ${vendedor}<br>
                        
                        <strong>Cliente:</strong> ${cliente.split('(')[0].trim()}
${cliente.includes('(') ? `<br><strong>Documento:</strong> ${cliente.match(/\((.*?)\)/)?.[1] || ''}` : ''}
                    </div>
                    <div class="divider"></div>
                    <div class="item-row" style="font-weight: bold; margin-bottom: 3px;">
                        <span>Cant | Descripción</span>
                        <span>Total</span>
                    </div>
                    ${productosHtml}
                    <div class="divider"></div>
                    <div class="totals">
                        <div class="item-row"><span>SUBTOTAL:</span><span>$ ${subtotal.toFixed(2)}</span></div>
                        <div class="item-row"><span>IVA (13%):</span><span>$ ${iva.toFixed(2)}</span></div>
                        <div class="item-row total-pagar"><span>TOTAL:</span><span>$ ${total.toFixed(2)}</span></div>
                    </div>
                    <div class="footer">
                        ¡SALUD Y BIENESTAR PARA TU FAMILIA!<br>
                        <strong>Gracias por su preferencia.</strong><br>
                        <small>Conserve su comprobante</small>
                    </div>
                </div>
            </body>
            </html>
        `);
        doc.close();

        setTimeout(() => {
            iframe.contentWindow.focus();
            iframe.contentWindow.print();
            document.body.removeChild(iframe);
        }, 500);
    }

    // ============================================
    // 13. LIMPIAR FORMULARIO
    // ============================================
    function limpiarFormulario() {
        productosVenta = [];
        $("#tbProducto tbody").empty();
        $("#cboBuscarProducto").val(null).trigger('change');
        $("#txtDocumentoCliente").val("");
        $("#txtNombreCliente").val("CONSUMIDOR FINAL");
        $("#cboFormaPago").val("");
        calcularTotales();
        actualizarEstadoTabla();
    }

    // ============================================
    // 14. INICIALIZAR
    // ============================================
    cargarFormasPago();
    calcularTotales();
    actualizarEstadoTabla();

    console.log("Sistema de ventas listo para usar");
});