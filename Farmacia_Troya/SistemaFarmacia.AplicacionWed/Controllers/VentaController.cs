using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.BLL.Interfaces;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class VentaController : Controller
    {
        private readonly FarmaciaTroyaContext _context;
        private readonly IVentaService _ventaService;
        private readonly IProductoService _productoService;

        public VentaController(FarmaciaTroyaContext context, IVentaService ventaService, IProductoService productoService)
        {
            _context = context;
            _ventaService = ventaService;
            _productoService = productoService;
        }

        // Obtener ID de usuario logueado
        private int ObtenerIdUsuarioLogueado()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }
            }

            // Si no hay usuario logueado, retornar 2 (Elena Brito - admin)
            Console.WriteLine("Usuario no autenticado, usando ID 2 (Elena Brito) por defecto");
            return 2;
        }

        // Obtener nombre de usuario logueado
        private string ObtenerNombreUsuarioLogueado()
        {
            if (User.Identity.IsAuthenticated)
            {
                var nombreClaim = User.FindFirst(ClaimTypes.Name);
                if (nombreClaim != null)
                {
                    return nombreClaim.Value;
                }
            }

            return "Elena Brito";
        }

        // MÉTODO ÚNICO: Extraer documento del string cliente O de la columna DocumentoCliente
        private string ExtraerDocumentoCliente(string cliente, string documentoCliente = null)
        {
            // 1. Primero usar la columna DocumentoCliente si existe y tiene valor
            if (!string.IsNullOrEmpty(documentoCliente))
                return documentoCliente;

            // 2. Si no, extraer del string cliente
            if (string.IsNullOrEmpty(cliente))
                return "N/A";

            // Si el cliente viene con documento entre paréntesis: "Nombre (001-123456-7890D)"
            if (cliente.Contains("(") && cliente.Contains(")"))
            {
                int inicio = cliente.IndexOf("(") + 1;
                int fin = cliente.IndexOf(")");
                if (inicio < fin)
                {
                    return cliente.Substring(inicio, fin - inicio).Trim();
                }
            }

            return "N/A";
        }

        // MÉTODO ÚNICO: Extraer nombre sin documento
        private string ExtraerNombreCliente(string cliente)
        {
            if (string.IsNullOrEmpty(cliente))
                return "CONSUMIDOR FINAL";

            // Remover documento entre paréntesis
            if (cliente.Contains("(") && cliente.Contains(")"))
            {
                int inicioParentesis = cliente.IndexOf("(");
                return cliente.Substring(0, inicioParentesis).Trim();
            }

            return cliente.Trim();
        }

        public IActionResult HistorialVenta() => View();
        public IActionResult NuevaVenta() => View();

        [HttpGet]
        public async Task<IActionResult> ListaFormasPago()
        {
            try
            {
                var lista = await _context.Formaspagos
                    .Select(f => new {
                        idFormPago = f.IdFormPago,
                        nombre = f.FormPago
                    })
                    .ToListAsync();

                return Json(lista);
            }
            catch (Exception ex)
            {
                return Json(new[] {
                    new { idFormPago = 1, nombre = "EFECTIVO" },
                    new { idFormPago = 2, nombre = "TARJETA" },
                    new { idFormPago = 3, nombre = "TRANSFERENCIA" }
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarProductosVenta(string term)
        {
            try
            {
                var productos = await _context.Productos
                    .Include(p => p.PrecioProductos)
                    .Where(p => p.NombreProducto.Contains(term))
                    .Select(p => new {
                        id = p.IdProducto,
                        text = $"{p.NombreProducto} - Stock: {(p.Transacciones.Sum(t => t.Cantidad) ?? 0)}",
                        precio = p.PrecioProductos.OrderByDescending(pp => pp.IdPrecioProducto)
                                   .FirstOrDefault().Precio ?? 0,
                        stock = p.Transacciones.Sum(t => t.Cantidad) ?? 0
                    })
                    .Take(10)
                    .ToListAsync();

                return Json(productos);
            }
            catch
            {
                return RedirectToAction("ObtenerProductos", "Producto", new { busqueda = term });
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerificarStock(int idProducto, int cantidad)
        {
            try
            {
                var producto = await _context.Productos
                    .Where(p => p.IdProducto == idProducto)
                    .Select(p => new {
                        stockActual = p.Transacciones.Sum(t => t.Cantidad) ?? 0,
                        nombre = p.NombreProducto
                    })
                    .FirstOrDefaultAsync();

                if (producto == null)
                    return Json(new { valido = false, mensaje = "Producto no encontrado" });

                if (producto.stockActual >= cantidad)
                    return Json(new { valido = true, mensaje = $"Stock suficiente: {producto.stockActual}" });
                else
                    return Json(new { valido = false, mensaje = $"Stock insuficiente. Disponible: {producto.stockActual}" });
            }
            catch (Exception ex)
            {
                return Json(new { valido = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== CONTROLADOR: RECIBIENDO VENTA ===");

                // Obtener usuario logueado
                int idUsuarioLogueado = ObtenerIdUsuarioLogueado();
                string nombreUsuarioLogueado = ObtenerNombreUsuarioLogueado();

                Console.WriteLine($"Usuario logueado: ID={idUsuarioLogueado}, Nombre={nombreUsuarioLogueado}");

                // Asignar usuario logueado al modelo
                modelo.IdUsuario = idUsuarioLogueado;

                Console.WriteLine($"Cliente: {modelo.Cliente}");
                Console.WriteLine($"IdFormPago: {modelo.IdFormPago}");
                Console.WriteLine($"IdUsuario (asignado): {modelo.IdUsuario}");
                Console.WriteLine($"TotalVenta: {modelo.TotalVenta}");

                if (modelo.Productos == null || modelo.Productos.Count == 0)
                {
                    return Json(new { status = false, mensaje = "No hay productos en la venta" });
                }

                foreach (var p in modelo.Productos)
                {
                    Console.WriteLine($"Producto DTO: ID={p.IdProducto}, Cantidad={p.Cantidad}, Precio={p.Precio}, IdPrecioProducto={p.IdPrecioProducto}");
                }

                var ventaCreada = await _ventaService.Registrar(modelo);

                return Json(new
                {
                    status = true,
                    objeto = new
                    {
                        idVenta = ventaCreada.IdVenta,
                        cliente = ventaCreada.Cliente,
                        total = ventaCreada.TotalVenta,
                        fecha = ventaCreada.FechaHoraVenta,
                        cantidadProductos = ventaCreada.CantidadProductosVenta,
                        usuario = nombreUsuarioLogueado
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR EN CONTROLADOR: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                string mensajeError = ex.Message;
                if (ex.InnerException != null)
                {
                    mensajeError += $" | Inner: {ex.InnerException.Message}";
                    if (ex.InnerException.InnerException != null)
                    {
                        mensajeError += $" | Inner2: {ex.InnerException.InnerException.Message}";
                    }
                }

                return Json(new
                {
                    status = false,
                    mensaje = $"Error: {mensajeError}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerHistorial(string buscarPor, string fechaInicio, string fechaFin, string numeroVenta)
        {
            var consulta = _context.Ventas
                .Include(v => v.IdUsuarioNavigation)
                .AsQueryable();

            if (buscarPor == "fecha" && !string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaFin))
            {
                DateTime inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1).AddSeconds(-1);
                consulta = consulta.Where(v => v.FechaHoraVenta >= inicio && v.FechaHoraVenta <= fin);
            }
            else if (buscarPor == "numero" && !string.IsNullOrEmpty(numeroVenta))
            {
                if (int.TryParse(numeroVenta, out int idVentaBusqueda))
                    consulta = consulta.Where(v => v.IdVenta == idVentaBusqueda);
            }

            var listaVentas = await consulta.OrderByDescending(v => v.IdVenta).ToListAsync();

            var dataFormateada = listaVentas.Select(v => new
            {
                fechaRegistro = v.FechaHoraVenta?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                numeroVenta = v.IdVenta.ToString().PadLeft(5, '0'),
                tipoDocumento = "Ticket",
                documentoCliente = ExtraerDocumentoCliente(v.Cliente ?? "", v.DocumentoCliente ?? ""), // ¡CAMBIADO!
                nombreCliente = ExtraerNombreCliente(v.Cliente ?? "").ToUpper(),
                total = Math.Abs(v.TotalVenta ?? 0).ToString("N2"),
                quienHizoVenta = v.IdUsuarioNavigation?.NombreUsuario ?? "Sistema",
                cantidadProductos = v.CantidadProductosVenta ?? 0,
                idVenta = v.IdVenta, // Para el botón detalle
                idPrecioProducto = v.IdPrecioProducto // Para debug
            }).ToList();

            return Json(new { data = dataFormateada });
        }

        [HttpGet]
        public async Task<IActionResult> DetalleVenta(int idVenta)
        {
            try
            {
                var venta = await _context.Ventas
                    .Include(v => v.IdUsuarioNavigation)
                    .FirstOrDefaultAsync(v => v.IdVenta == idVenta);

                if (venta == null)
                    return Json(new { data = new List<object>(), ventaInfo = new { } });

                var detalle = await _context.Transacciones
                    .Where(t => t.IdVenta == idVenta)
                    .Include(t => t.IdProductoNavigation)
                    .ToListAsync();

                var data = detalle.Select(t => {
                    // Obtener el precio actual del producto
                    decimal precioProd = _context.PrecioProductos
                        .Where(pp => pp.IdProducto == t.IdProducto)
                        .OrderByDescending(pp => pp.IdPrecioProducto)
                        .Select(pp => pp.Precio)
                        .FirstOrDefault() ?? 0;

                    int cant = Math.Abs(t.Cantidad ?? 0);
                    decimal total = cant * precioProd;

                    return new
                    {
                        producto = t.IdProductoNavigation?.NombreProducto ?? "N/A",
                        cantidad = cant,
                        precio = precioProd.ToString("N2"),
                        total = total.ToString("N2")
                    };
                }).ToList();

                // Calcular subtotal e IVA correctamente (13% incluido)
                decimal subtotal = data.Sum(d => decimal.Parse(d.total));
                decimal iva = subtotal * 0.13m; // 13% IVA
                decimal totalVenta = subtotal + iva;

                // Extraer documento y nombre del cliente
                string documentoCliente = ExtraerDocumentoCliente(venta.Cliente ?? "", venta.DocumentoCliente ?? ""); // ¡CAMBIADO!
                string nombreCliente = ExtraerNombreCliente(venta.Cliente ?? "").ToUpper();

                return Json(new
                {
                    data = data,
                    ventaInfo = new
                    {
                        fecha = venta.FechaHoraVenta?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                        numero = venta.IdVenta.ToString().PadLeft(5, '0'),
                        cliente = nombreCliente,
                        documento = documentoCliente,
                        usuario = venta.IdUsuarioNavigation?.NombreUsuario ?? "Sistema",
                        subtotal = subtotal.ToString("N2"),
                        iva = iva.ToString("N2"),
                        total = totalVenta.ToString("N2")
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en DetalleVenta: {ex.Message}");
                return Json(new { data = new List<object>(), ventaInfo = new { } });
            }
        }

        // Endpoint para obtener usuario actual
        [HttpGet]
        public IActionResult ObtenerUsuarioActual()
        {
            var usuario = new
            {
                id = ObtenerIdUsuarioLogueado(),
                nombre = ObtenerNombreUsuarioLogueado()
            };

            return Json(usuario);
        }
    }
}



/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO - VENTA CONTROLLER

DESCRIPCION:
Es el encargado de procesar las ventas en el mostrador. Su trabajo es asegurar que 
el cliente reciba sus productos, que se cobre el monto correcto (con IVA incluido) 
y que el sistema sepa quien hizo la venta. Ademas, permite consultar ventas pasadas 
para reimprimir tickets o ver detalles.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IVentaService (BLL): 
   - Es el "cerebro" que procesa el registro de la venta. Se encarga de restar 
     el stock y guardar la transaccion de forma segura.

2. IProductoService y FarmaciaTroyaContext:
   - Se usan para buscar productos por nombre en tiempo real y, lo mas importante, 
     para "Verificar Stock" antes de vender, evitando vender algo que no hay.

3. Claims / Seguridad:
   - El controlador identifica automaticamente quien esta sentado frente a la computadora 
     (Usuario Logueado) para que el ticket salga con su nombre.

4. Formaspagos (DAL):
   - Se conecta a la tabla de pagos para saber si el cliente pago con 
     Efectivo, Tarjeta o Transferencia.

5. Transacciones (Entity):
   - Al consultar un detalle de venta, este controlador busca en las transacciones 
     para listar exactamente que medicinas se llevo el cliente en esa operacion.
********************************************************************************************
*/




