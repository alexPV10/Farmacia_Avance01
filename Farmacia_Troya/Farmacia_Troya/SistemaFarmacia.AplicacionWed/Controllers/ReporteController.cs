using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ReporteController : Controller
    {
        private readonly FarmaciaTroyaContext _context;

        public ReporteController(FarmaciaTroyaContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerReporteVentas(string fechaInicio, string fechaFin)
        {
            try
            {
                // Validar fechas
                if (string.IsNullOrEmpty(fechaInicio) || string.IsNullOrEmpty(fechaFin))
                    return Json(new { data = new List<object>() });

                // Convertir formato dd/MM/yyyy a DateTime
                DateTime inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1).AddSeconds(-1);

                // ✅ INCLUIR CLIENTES (CORREGIDO)
                var ventas = await _context.Ventas
                    .Include(v => v.Transacciones)
                        .ThenInclude(t => t.IdProductoNavigation)
                    .Include(v => v.IdClienteNavigation)  // 👈 NUEVO: Incluir datos del cliente
                    .Where(v => v.FechaHoraVenta >= inicio && v.FechaHoraVenta <= fin)
                    .OrderByDescending(v => v.FechaHoraVenta)
                    .ToListAsync();

                // Si no hay ventas, retornar vacío
                if (!ventas.Any())
                    return Json(new { data = new List<object>() });

                // Obtener el precio más reciente de cada producto
                var precios = await _context.PrecioProductos
                    .GroupBy(p => p.IdProducto)
                    .Select(g => g.OrderByDescending(p => p.IdPrecioProducto).FirstOrDefault())
                    .ToDictionaryAsync(p => p.IdProducto, p => p.Precio ?? 0);

                var reporte = new List<object>();

                foreach (var venta in ventas)
                {
                    // Saltar ventas sin transacciones
                    if (venta.Transacciones == null || !venta.Transacciones.Any())
                        continue;

                    // ✅ OBTENER DATOS DEL CLIENTE DESDE LA NAVEGACIÓN (CORREGIDO)
                    string documentoCliente = venta.IdClienteNavigation?.Dui ?? "N/A";
                    string nombreCliente = venta.IdClienteNavigation?.Nombre?.ToUpper() ?? "CONSUMIDOR FINAL";

                    // Calcular subtotal e IVA (13% incluido)
                    decimal totalVenta = venta.TotalVenta ?? 0;
                    decimal subtotalVenta = totalVenta / 1.13m;
                    decimal ivaVenta = totalVenta - subtotalVenta;

                    foreach (var trans in venta.Transacciones.Where(t => t.TipoTransaccion == "Ventas"))
                    {
                        int cantidad = Math.Abs(trans.Cantidad ?? 0);
                        if (cantidad == 0) continue;

                        decimal precioProducto = 0;
                        if (trans.IdProducto.HasValue && precios.ContainsKey(trans.IdProducto.Value))
                            precioProducto = precios[trans.IdProducto.Value];

                        decimal totalProducto = cantidad * precioProducto;

                        reporte.Add(new
                        {
                            fechaRegistro = venta.FechaHoraVenta?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                            numeroVenta = venta.IdVenta.ToString().PadLeft(5, '0'),
                            tipoDocumento = "Ticket",
                            documentoCliente = documentoCliente,
                            nombreCliente = nombreCliente,
                            subtotalVenta = subtotalVenta.ToString("N2"),
                            ivaVenta = ivaVenta.ToString("N2"),
                            totalVenta = totalVenta.ToString("N2"),
                            producto = trans.IdProductoNavigation?.NombreProducto ?? "N/A",
                            cantidad = cantidad,
                            precio = precioProducto.ToString("N2"),
                            total = totalProducto.ToString("N2")
                        });
                    }
                }

                return Json(new { data = reporte });
            }
            catch (Exception ex)
            {
                // Opcional: loguear el error
                Console.WriteLine($"Error en ObtenerReporteVentas: {ex.Message}");
                return Json(new { data = new List<object>() });
            }
        }

        // ✅ ELIMINAR LOS MÉTODOS AUXILIARES (YA NO SON NECESARIOS)
        // private string ExtraerDocumento(string cliente) { ... }
        // private string ExtraerNombre(string cliente) { ... }
    }
}