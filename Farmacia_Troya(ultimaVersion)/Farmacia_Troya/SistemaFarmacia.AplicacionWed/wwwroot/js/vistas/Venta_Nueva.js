// Venta_Nueva.js
$(document).ready(function () {
    console.log("✅ Sistema de ventas iniciado");

    // arreglo para guardar los productos agregados al carrito
    let productosVenta = [];
    // objeto para guardar el cliente seleccionado
    let clienteSeleccionado = null;

    // carga las formas de pago desde el servidor
    function cargarFormasPago() {
        $.ajax({
            url: "/Venta/ListaFormasPago",
            type: "GET",
            success: function (data) {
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
                // si falla, carga opciones por defecto
                $("#cboFormaPago").html(`
                    <option value="">Seleccionar Forma de Pago</option>
                    <option value="1">EFECTIVO</option>
                    <option value="2">TARJETA</option>
                `);
            }
        });
    }

    // configura el buscador de clientes con select2
    function inicializarBuscadorClientes() {
        // carga el consumidor final por defecto
        $.ajax({
            url: "/Clientes/ObtenerConsumidorFinal",
            type: "GET",
            success: function (consumidor) {
                clienteSeleccionado = consumidor;
                $("#txtNombreCliente").val(consumidor.nombre);
                $("#txtDocumentoCliente").val(consumidor.dui || "");
                $("#txtIdCliente").val(consumidor.id);
            }
        });

        // configura el select2 para buscar clientes
        $('#cboBuscarCliente').select2({
            ajax: {
                url: "/Clientes/BuscarClientes",
                dataType: 'json',
                delay: 300,
                data: function (params) {
                    return { termino: params.term || "" };
                },
                processResults: function (data) {
                    let resultados = data.map(c => ({
                        id: c.id,
                        text: `${c.nombre} ${c.dui ? `- ${c.dui}` : ''}`,
                        nombre: c.nombre,
                        dui: c.dui,
                        telefono: c.telefono,
                        correo: c.correo
                    }));

                    resultados.unshift({
                        id: 0,
                        dui: "",
                        telefono: "",
                        correo: ""
                    });

                    return { results: resultados };
                }
            },
            placeholder: 'Buscar cliente por nombre o DUI...',
            minimumInputLength: 1,
            allowClear: true,
            width: '100%',
            language: {
                noResults: function () { return "No se encontraron clientes"; },
                searching: function () { return "Buscando..."; }
            }
        });

        // cuando selecciona un cliente, guarda los datos
        $('#cboBuscarCliente').on('select2:select', function (e) {
            const data = e.params.data;
            clienteSeleccionado = {
                id: data.id,
                nombre: data.nombre,
                dui: data.dui,
                telefono: data.telefono,
                correo: data.correo
            };

            $("#txtNombreCliente").val(data.nombre);
            $("#txtDocumentoCliente").val(data.dui || "");
            $("#txtIdCliente").val(data.id);
        });

        // cuando limpia la seleccion, vuelve a consumidor final
        $('#cboBuscarCliente').on('select2:clear', function () {
            $.ajax({
                url: "/Clientes/ObtenerConsumidorFinal",
                type: "GET",
                success: function (consumidor) {
                    clienteSeleccionado = consumidor;
                    $("#txtNombreCliente").val(consumidor.nombre);
                    $("#txtDocumentoCliente").val(consumidor.dui || "");
                    $("#txtIdCliente").val(consumidor.id);
                }
            });
        });
    }

    // abre el modal para crear un nuevo cliente
    $("#btnNuevoCliente").click(function () {
        $("#modalNuevoCliente").modal("show");
        $("#formNuevoCliente")[0].reset();
    });

    // guarda un nuevo cliente
    $("#btnGuardarCliente").click(function () {
        const nuevoCliente = {
            nombre: $("#txtClienteNombre").val().trim(),
            telefono: $("#txtClienteTelefono").val().trim(),
            correo: $("#txtClienteCorreo").val().trim(),
            dui: $("#txtClienteDui").val().trim()
        };

        if (!nuevoCliente.nombre) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'El nombre del cliente es obligatorio',
                confirmButtonColor: '#2daae1'
            });
            return;
        }

        $('.modal-content').LoadingOverlay('show');

        $.ajax({
            url: "/Clientes/Crear",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(nuevoCliente),
            success: function (response) {
                $('.modal-content').LoadingOverlay('hide');

                if (response.estado) {
                    $("#modalNuevoCliente").modal("hide");

                    const clienteCreado = response.objeto;
                    clienteSeleccionado = clienteCreado;
                    $("#txtNombreCliente").val(clienteCreado.nombre);
                    $("#txtDocumentoCliente").val(clienteCreado.dui || "");
                    $("#txtIdCliente").val(clienteCreado.idCliente);

                    // agrega el nuevo cliente al select2
                    const newOption = new Option(
                        `${clienteCreado.nombre} ${clienteCreado.dui ? `- ${clienteCreado.dui}` : ''}`,
                        clienteCreado.idCliente,
                        true,
                        true
                    );
                    $('#cboBuscarCliente').append(newOption).trigger('change');

                    Swal.fire({
                        icon: 'success',
                        title: 'Éxito',
                        text: 'Cliente registrado correctamente',
                        confirmButtonColor: '#2daae1'
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: response.mensaje,
                        confirmButtonColor: '#2daae1'
                    });
                }
            },
            error: function () {
                $('.modal-content').LoadingOverlay('hide');
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudo crear el cliente',
                    confirmButtonColor: '#2daae1'
                });
            }
        });
    });

    // configura el buscador de productos con select2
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

    // cuando selecciona un producto, lo agrega al carrito
    $('#cboBuscarProducto').on('select2:select', function (e) {
        const producto = e.params.data;

        // verifica stock
        if (producto.stock <= 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Sin Stock',
                text: 'Este producto no tiene stock disponible',
                confirmButtonColor: '#2daae1'
            });
            $(this).val(null).trigger('change');
            return;
        }

        // verifica que no este ya en la lista
        if (productosVenta.some(p => p.id === producto.id)) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'Este producto ya está en la lista',
                confirmButtonColor: '#2daae1'
            });
            $(this).val(null).trigger('change');
            return;
        }

        agregarProductoATabla(producto);
        $(this).val(null).trigger('change');
    });

    // agrega un producto a la tabla del carrito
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

        const fila = `
            <tr data-id="${item.id}" data-idtabla="${idTabla}">
                <td class="text-center">
                    <button class="btn-eliminar-producto" title="Eliminar">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
                <td>${item.nombre}</td>
                <td class="text-center">
                    <input type="number" class="txt-cantidad" 
                           value="${item.cantidad}" min="1" max="${item.stockDisponible}"
                           data-id="${idTabla}">
                </td>
                <td class="text-right precio-unitario">$${item.precioUnitario.toFixed(2)}</td>
                <td class="text-right total-producto">$${(item.precioUnitario * item.cantidad).toFixed(2)}</td>
            </tr>`;

        $("#tbProducto tbody").append(fila);
        calcularTotales();
        actualizarEstadoTabla();
    }

    // elimina un producto del carrito
    $(document).on('click', '.btn-eliminar-producto', function () {
        const fila = $(this).closest('tr');
        const idTabla = parseInt(fila.data('idtabla'));

        Swal.fire({
            title: '¿Eliminar producto?',
            text: 'Este producto se quitará del carrito',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                productosVenta = productosVenta.filter(p => p.idTabla !== idTabla);
                fila.remove();
                calcularTotales();
                actualizarEstadoTabla();

                Swal.fire({
                    icon: 'success',
                    title: 'Eliminado',
                    text: 'Producto eliminado del carrito',
                    showConfirmButton: false,
                    timer: 1500
                });
            }
        });
    });

    // actualiza la cantidad de un producto
    $(document).on('change', '.txt-cantidad', function () {
        const idTabla = parseInt($(this).data('id'));
        let nuevaCantidad = parseInt($(this).val()) || 1;

        if (nuevaCantidad < 1) {
            $(this).val(1);
            nuevaCantidad = 1;
        }

        const producto = productosVenta.find(p => p.idTabla === idTabla);
        if (producto) {
            // verifica stock disponible
            if (nuevaCantidad > producto.stockDisponible) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Stock Insuficiente',
                    text: `Stock disponible: ${producto.stockDisponible} unidades`,
                    confirmButtonColor: '#2daae1'
                });
                $(this).val(producto.cantidad);
                return;
            }

            producto.cantidad = nuevaCantidad;

            const fila = $(this).closest('tr');
            const precio = producto.precioUnitario;
            const total = precio * nuevaCantidad;

            fila.find('.total-producto').text('$' + total.toFixed(2));
            calcularTotales();
        }
    });

    // calcula subtotal, iva y total de la venta
    function calcularTotales() {
        let subtotalConIva = 0;

        productosVenta.forEach(producto => {
            subtotalConIva += producto.precioUnitario * producto.cantidad;
        });

        const subtotalSinIva = subtotalConIva / 1.13;
        const iva = subtotalConIva - subtotalSinIva;
        const total = subtotalConIva;

        $("#lblSubTotal").text('$' + subtotalSinIva.toFixed(2));
        $("#lblIGV").text('$' + iva.toFixed(2));
        $("#lblTotal").text('$' + total.toFixed(2));

        window.subtotalVenta = subtotalSinIva;
        window.ivaVenta = iva;
        window.totalVenta = total;
    }

    // muestra u oculta la tabla segun si hay productos
    function actualizarEstadoTabla() {
        const cantidad = productosVenta.length;
        $('#contadorProductos span').text(cantidad + ' producto' + (cantidad !== 1 ? 's' : ''));

        if (cantidad === 0) {
            $('#sinProductos').show();
            $("#tbProducto").hide();
        } else {
            $('#sinProductos').hide();
            $("#tbProducto").show();
        }
    }

    // obtiene el usuario que esta logueado
    function obtenerUsuarioLogueado() {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: "/Venta/ObtenerUsuarioActual",
                type: "GET",
                success: function (usuario) {
                    resolve(usuario);
                },
                error: function () {
                    // si falla, devuelve un usuario por defecto
                    resolve({ id: 2, nombre: "Elena Brito" });
                }
            });
        });
    }

    // obtiene el precio actual de un producto
    async function obtenerPrecioProducto(idProducto) {
        try {
            const response = await fetch(`/Producto/ObtenerPrecioActual?idProducto=${idProducto}`);
            if (response.ok) {
                const data = await response.json();
                return data;
            }
            return { idPrecioProducto: 0, precio: 0 };
        } catch (error) {
            console.error(`Error obteniendo precio para producto ${idProducto}:`, error);
            return { idPrecioProducto: 0, precio: 0 };
        }
    }

    // termina la venta y la guarda en la base de datos
    $("#btnTerminarVenta").click(async function () {
        // verifica que el negocio este configurado
        const configurado = await verificarNegocioConfigurado();
        if (!configurado) return;

        if (productosVenta.length === 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'Debe agregar al menos un producto',
                confirmButtonColor: '#2daae1'
            });
            return;
        }

        const formaPago = $("#cboFormaPago").val();
        const formaPagoTexto = $("#cboFormaPago option:selected").text();

        if (!formaPago) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'Seleccione una forma de pago',
                confirmButtonColor: '#2daae1'
            });
            return;
        }

        if (!clienteSeleccionado) {
            Swal.fire({
                icon: 'warning',
                title: 'Atención',
                text: 'Debe seleccionar un cliente',
                confirmButtonColor: '#2daae1'
            });
            return;
        }

        const total = window.totalVenta || 0;
        const cantidadTotal = productosVenta.reduce((sum, p) => sum + p.cantidad, 0);

        Swal.fire({
            title: 'Preparando venta...',
            text: 'Obteniendo información de precios',
            allowOutsideClick: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });

        try {
            const usuario = await obtenerUsuarioLogueado();

            // obtiene el id de precio para cada producto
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

            const ventaData = {
                IdCliente: clienteSeleccionado.id,
                IdFormPago: parseInt(formaPago),
                IdUsuario: usuario.id,
                TotalVenta: total,
                Productos: productosConPrecio
            };

            // muestra confirmacion antes de guardar
            const result = await Swal.fire({
                title: '¿Confirmar Venta?',
                html: `
                <div style="text-align: left; padding: 10px;">
                    <p style="margin: 5px 0;"><strong>Cliente:</strong> ${clienteSeleccionado.nombre}</p>
                    ${clienteSeleccionado.dui ? `<p style="margin: 5px 0;"><strong>DUI:</strong> ${clienteSeleccionado.dui}</p>` : ''}
                    <p style="margin: 5px 0;"><strong>Vendedor:</strong> ${usuario.nombre}</p>
                    <p style="margin: 5px 0;"><strong>Forma de Pago:</strong> ${formaPagoTexto}</p>
                    <p style="margin: 5px 0;"><strong>Cantidad Productos:</strong> ${cantidadTotal}</p>
                    <p style="margin: 5px 0;"><strong>Total:</strong> $${total.toFixed(2)}</p>
                </div>
            `,
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#1b2861',
                cancelButtonColor: '#64748b',
                confirmButtonText: 'Sí, confirmar venta',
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
                        <div style="text-align: left; padding: 10px;">
                            <p style="margin: 5px 0;"><strong>Número de Venta:</strong> ${data.objeto?.idVenta || '000'}</p>
                            <p style="margin: 5px 0;"><strong>Cliente:</strong> ${clienteSeleccionado.nombre}</p>
                            ${clienteSeleccionado.dui ? `<p style="margin: 5px 0;"><strong>DUI:</strong> ${clienteSeleccionado.dui}</p>` : ''}
                            <p style="margin: 5px 0;"><strong>Vendedor:</strong> ${usuario.nombre}</p>
                            <p style="margin: 5px 0;"><strong>Total:</strong> $${total.toFixed(2)}</p>
                            <p style="margin: 5px 0;"><strong>Fecha:</strong> ${new Date().toLocaleString()}</p>
                        </div>
                    `,
                        icon: 'success',
                        confirmButtonColor: '#1b2861',
                        confirmButtonText: 'Aceptar',
                        showCancelButton: true,
                        cancelButtonText: 'Imprimir Ticket'
                    }).then((printResult) => {
                        if (printResult.isDismissed) {
                            imprimirTicket(data.objeto, clienteSeleccionado, usuario.nombre, productosVenta, total, formaPagoTexto);
                        }
                        limpiarFormulario();
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: data.mensaje || 'Error al registrar la venta',
                        confirmButtonColor: '#2daae1'
                    });
                }
            }
        } catch (error) {
            Swal.close();
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'No se pudo registrar la venta: ' + error.message,
                confirmButtonColor: '#2daae1'
            });
        }
    });

    // verifica que el negocio tenga los datos minimos configurados
    async function verificarNegocioConfigurado() {
        try {
            const response = await fetch("/Negocio/Obtener");
            const negocio = await response.json();

            if (!negocio.nit || !negocio.direccion || !negocio.telefono) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Configuración pendiente',
                    html: `
                <div style="text-align: center;">
                    <i class="fas fa-store" style="font-size: 3rem; color: #f59e0b; margin-bottom: 15px;"></i>
                    <p>El administrador debe configurar los datos del negocio antes de generar ventas.</p>
                    <p style="margin-top: 10px; font-weight: bold;">Ir a: Administración → Negocio</p>
                </div>
            `,
                    confirmButtonColor: '#1b2861',
                    confirmButtonText: 'Entendido'
                });
                return false;
            }
            return true;
        } catch (error) {
            console.error("Error verificando negocio:", error);
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'No se pudo verificar la configuración del negocio',
                confirmButtonColor: '#2daae1'
            });
            return false;
        }
    }

    // imprime el ticket de la venta
    function imprimirTicket(datosVenta, cliente, vendedor, productos, total, formaPago) {
        Swal.fire({
            title: 'Preparando ticket...',
            text: 'Obteniendo datos del negocio',
            allowOutsideClick: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });

        $.ajax({
            url: "/Negocio/Obtener",
            type: "GET",
            success: function (negocio) {
                Swal.close();

                const datosCompletos = validarDatosNegocio(negocio);

                if (!datosCompletos.configurado) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Configuración pendiente',
                        html: `
                        <div style="text-align: center;">
                            <i class="fas fa-store" style="font-size: 3rem; color: #f59e0b; margin-bottom: 15px;"></i>
                            <p>Faltan los siguientes datos para el ticket:</p>
                            <ul style="color: #ef4444; text-align: left; margin-top: 10px;">
                                ${datosCompletos.faltantes.join('')}
                            </ul>
                            <p style="margin-top: 15px;">Configure los datos en <strong>Administración → Negocio</strong>.</p>
                        </div>
                    `,
                        confirmButtonColor: '#1b2861',
                        confirmButtonText: 'Imprimir igual',
                        showCancelButton: true,
                        cancelButtonText: 'Cancelar'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            generarTicketConDatos(negocio, datosVenta, cliente, vendedor, productos, total, formaPago);
                        }
                    });
                } else {
                    generarTicketConDatos(negocio, datosVenta, cliente, vendedor, productos, total, formaPago);
                }
            },
            error: function () {
                Swal.close();
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudieron obtener los datos del negocio',
                    confirmButtonColor: '#1b2861'
                });
            }
        });
    }

    // valida que el negocio tenga los campos necesarios
    function validarDatosNegocio(negocio) {
        const camposRequeridos = [
            { nombre: 'nombreComercial', etiqueta: 'Nombre Comercial' },
            { nombre: 'nit', etiqueta: 'NIT' },
            { nombre: 'direccion', etiqueta: 'Dirección' },
            { nombre: 'telefono', etiqueta: 'Teléfono' },
            { nombre: 'giro', etiqueta: 'Giro' }
        ];

        const faltantes = [];
        let configurado = true;

        camposRequeridos.forEach(campo => {
            if (!negocio[campo.nombre] || negocio[campo.nombre].trim() === '') {
                configurado = false;
                faltantes.push(`<li style="margin-left: 20px;">❌ ${campo.etiqueta}</li>`);
            }
        });

        return {
            configurado: configurado,
            faltantes: faltantes.length > 0 ? faltantes : ['<li>Todos los datos están completos</li>']
        };
    }

    // genera el html del ticket y lo imprime
    function generarTicketConDatos(negocio, datosVenta, cliente, vendedor, productos, total, formaPago) {
        let productosHtml = "";
        let subtotalSinIva = 0;

        productos.forEach(p => {
            const totalProducto = p.precioUnitario * p.cantidad;
            subtotalSinIva += totalProducto / (1 + (negocio.impuesto / 100));
            productosHtml += `
        <div class="producto">
            ${p.cantidad} ${p.nombre}
            <div class="sub">
                <span>$${p.precioUnitario.toFixed(2)} x ${p.cantidad}</span>
                <span>$${totalProducto.toFixed(2)}</span>
            </div>
        </div>`;
        });

        const iva = total - subtotalSinIva;

        const fecha = new Date();
        const fechaStr = `${fecha.getDate().toString().padStart(2, '0')}/${(fecha.getMonth() + 1).toString().padStart(2, '0')}/${fecha.getFullYear()} ${fecha.getHours() % 12 || 12}:${fecha.getMinutes().toString().padStart(2, '0')} ${fecha.getHours() >= 12 ? 'p.m.' : 'a.m.'}`;

        const iframe = document.createElement('iframe');
        iframe.style.display = 'none';
        document.body.appendChild(iframe);

        const doc = iframe.contentWindow.document;
        doc.write(`
    <!DOCTYPE html>
    <html lang="es">
    <head>
        <meta charset="UTF-8">
        <title>Ticket Farmacia Troya</title>
        <style>
            body {
                font-family: monospace;
                margin: 0;
                padding: 0;
                background: #fff;
            }
            .ticket {
                width: 280px;
                margin: 0 auto;
                padding: 10px;
                background: white;
            }
            .center {
                text-align: center;
            }
            hr {
                border: none;
                border-top: 1px dashed #1b2861;
                margin: 8px 0;
            }
            .producto {
                margin-bottom: 8px;
            }
            .sub {
                display: flex;
                justify-content: space-between;
                padding-left: 10px;
                font-size: 11px;
            }
            .total {
                font-weight: bold;
                font-size: 14px;
                display: flex;
                justify-content: space-between;
            }
            .header-info {
                font-size: 11px;
                margin: 2px 0;
            }
        </style>
    </head>
    <body>
        <div class="ticket">
            <div class="center">
                <b>${negocio.nombreComercial || 'FARMACIA TROYA'}</b><br>
                ${negocio.razonSocial || ''}<br>
                ${negocio.direccion || ''}<br>
                Tel: ${negocio.telefono || ''}<br><br>
                
                NIT: ${negocio.nit || ''}<br>
                NRC: ${negocio.nrc || ''}<br>
                Giro: ${negocio.giro || 'Productos Farmacéuticos'}<br>
            </div>

            <hr>

            <div class="header-info">
                Ticket: ${(datosVenta?.idVenta || '000').toString().padStart(8, '0')}<br>
                Caja: 01<br>
                Cajero: ${vendedor}<br>
                Fecha: ${fechaStr}
            </div>

            <hr>

            ${productosHtml}

            <hr>

            <div class="sub">
                <span>SUBTOTAL</span>
                <span>$${subtotalSinIva.toFixed(2)}</span>
            </div>

            <div class="sub">
                <span>IVA (${negocio.impuesto}%)</span>
                <span>$${iva.toFixed(2)}</span>
            </div>

            <hr>

            <div class="total">
                <span>TOTAL</span>
                <span>$${total.toFixed(2)}</span>
            </div>

            <hr>

            <div class="header-info">
                Forma de pago: ${formaPago}
            </div>

            <hr>

            <div class="center">
                Gracias por confiar en<br>
                <b>${negocio.nombreComercial || 'Farmacia Troya'}</b><br><br>
                
                No deje los medicamentos<br>
                al alcance de los niños
            </div>
        </div>
    </body>
    </html>
    `);
        doc.close();

        setTimeout(() => {
            iframe.contentWindow.focus();
            iframe.contentWindow.print();
            setTimeout(() => {
                document.body.removeChild(iframe);
            }, 500);
        }, 500);
    }

    // limpia el formulario para empezar una nueva venta
    function limpiarFormulario() {
        productosVenta = [];
        $("#tbProducto tbody").empty();
        $("#cboBuscarProducto").val(null).trigger('change');
        $("#cboFormaPago").val("").trigger('change');

        $.ajax({
            url: "/Clientes/ObtenerConsumidorFinal",
            type: "GET",
            success: function (consumidor) {
                clienteSeleccionado = consumidor;
                $("#txtNombreCliente").val(consumidor.nombre);
                $("#txtDocumentoCliente").val(consumidor.dui || "");
                $("#txtIdCliente").val(consumidor.id);
                $('#cboBuscarCliente').val(null).trigger('change');
            }
        });

        calcularTotales();
        actualizarEstadoTabla();
    }

    // limpia todo el carrito
    $("#btnLimpiar").on('click', function () {
        Swal.fire({
            title: '¿Limpiar todo?',
            text: 'Se borrarán todos los productos del carrito',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#1b2861',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Sí, limpiar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                limpiarFormulario();
                Swal.fire({
                    icon: 'success',
                    title: 'Limpio',
                    text: 'Carrito vaciado correctamente',
                    showConfirmButton: false,
                    timer: 1500
                });
            }
        });
    });

    // inicializa todo al cargar la pagina
    cargarFormasPago();
    inicializarBuscadorClientes();
    calcularTotales();
    actualizarEstadoTabla();
});