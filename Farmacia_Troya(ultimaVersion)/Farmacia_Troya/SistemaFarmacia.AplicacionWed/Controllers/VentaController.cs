using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.BLL.Interfaces;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class VentaController : Controller
    {
        private readonly FarmaciaTroyaContext _context;
        private readonly IVentaService _ventaService;
        private readonly IProductoService _productoService;
        private readonly IClienteService _clienteService; // NUEVO

        public VentaController(
            FarmaciaTroyaContext context,
            IVentaService ventaService,
            IProductoService productoService,
            IClienteService clienteService) // NUEVO
        {
            _context = context;
            _ventaService = ventaService;
            _productoService = productoService;
            _clienteService = clienteService;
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
            return 2; // Elena Brito por defecto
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
            catch
            {
                return Json(new[] {
                    new { idFormPago = 1, nombre = "EFECTIVO" },
                    new { idFormPago = 2, nombre = "TARJETA" },
                    new { idFormPago = 3, nombre = "TRANSFERENCIA" }
                });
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

                Console.WriteLine($"IdCliente: {modelo.IdCliente}");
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

                // Obtener información del cliente para la respuesta
                string nombreCliente = "CONSUMIDOR FINAL";
                if (modelo.IdCliente.HasValue && modelo.IdCliente.Value > 0)
                {
                    var cliente = await _clienteService.ObtenerPorId(modelo.IdCliente.Value);
                    nombreCliente = cliente?.Nombre ?? "CONSUMIDOR FINAL";
                }

                return Json(new
                {
                    status = true,
                    objeto = new
                    {
                        idVenta = ventaCreada.IdVenta,
                        idCliente = ventaCreada.IdCliente,
                        nombreCliente = nombreCliente,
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
                .Include(v => v.IdClienteNavigation) // NUEVO: incluir cliente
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
                // ✅ AHORA USAMOS IdClienteNavigation
                documentoCliente = v.IdClienteNavigation?.Dui ?? "N/A",
                nombreCliente = v.IdClienteNavigation?.Nombre?.ToUpper() ?? "CONSUMIDOR FINAL",
                total = Math.Abs(v.TotalVenta ?? 0).ToString("N2"),
                quienHizoVenta = v.IdUsuarioNavigation?.NombreUsuario ?? "Sistema",
                cantidadProductos = v.CantidadProductosVenta ?? 0,
                idVenta = v.IdVenta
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
                    .Include(v => v.IdClienteNavigation) // NUEVO
                    .FirstOrDefaultAsync(v => v.IdVenta == idVenta);

                if (venta == null)
                    return Json(new { data = new List<object>(), ventaInfo = new { } });

                var detalle = await _context.Transacciones
                    .Where(t => t.IdVenta == idVenta)
                    .Include(t => t.IdProductoNavigation)
                    .ToListAsync();

                var data = detalle.Select(t => {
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

                decimal subtotal = data.Sum(d => decimal.Parse(d.total));
                decimal iva = subtotal * 0.13m;
                decimal totalVenta = subtotal + iva;

                // ✅ AHORA USAMOS IdClienteNavigation
                string documentoCliente = venta.IdClienteNavigation?.Dui ?? "N/A";
                string nombreCliente = venta.IdClienteNavigation?.Nombre?.ToUpper() ?? "CONSUMIDOR FINAL";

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