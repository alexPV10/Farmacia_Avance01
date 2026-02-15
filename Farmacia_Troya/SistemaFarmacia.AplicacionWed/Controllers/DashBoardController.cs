using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class DashBoardController : Controller
    {
        private readonly FarmaciaTroyaContext _context;

        public DashBoardController(FarmaciaTroyaContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerResumen()
        {
            try
            {
                // 1. Total de ventas (últimos 30 días)
                var fechaInicio = DateTime.Now.AddDays(-30);
                var totalVentas = await _context.Ventas
                    .Where(v => v.FechaHoraVenta >= fechaInicio)
                    .CountAsync();

                // 2. Total de ingresos (últimos 30 días)
                var totalIngresos = await _context.Ventas
                    .Where(v => v.FechaHoraVenta >= fechaInicio)
                    .SumAsync(v => v.TotalVenta ?? 0);

                // 3. Total de productos con stock > 0
                var totalProductos = await _context.Productos
                    .Where(p => p.Transacciones.Sum(t => t.Cantidad ?? 0) > 0)
                    .CountAsync();

                // 4. Total de categorías (Marcas + Presentaciones)
                var totalCategorias = await _context.Marcas.CountAsync() +
                                     await _context.Presentaciones.CountAsync();

                return Json(new
                {
                    totalVentas,
                    totalIngresos = Math.Round(totalIngresos, 2),
                    totalProductos,
                    totalCategorias
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    totalVentas = 0,
                    totalIngresos = 0,
                    totalProductos = 0,
                    totalCategorias = 0
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerVentasUltimos7Dias()
        {
            try
            {
                var fechaInicio = DateTime.Now.AddDays(-7);
                var fechaFin = DateTime.Now;

                var ventasPorDia = await _context.Ventas
                    .Where(v => v.FechaHoraVenta >= fechaInicio && v.FechaHoraVenta <= fechaFin)
                    .GroupBy(v => v.FechaHoraVenta.Value.Date)
                    .Select(g => new
                    {
                        Fecha = g.Key,
                        Total = g.Sum(v => v.TotalVenta ?? 0),
                        Cantidad = g.Count()
                    })
                    .OrderBy(x => x.Fecha)
                    .ToListAsync();

                // Rellenar días sin ventas
                var resultado = new List<object>();
                for (int i = 6; i >= 0; i--)
                {
                    var fecha = DateTime.Now.AddDays(-i).Date;
                    var ventaDia = ventasPorDia.FirstOrDefault(v => v.Fecha == fecha);

                    resultado.Add(new
                    {
                        fecha = fecha.ToString("dd/MM"),
                        total = ventaDia?.Total ?? 0,
                        cantidad = ventaDia?.Cantidad ?? 0
                    });
                }

                return Json(resultado);
            }
            catch (Exception ex)
            {
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerProductosMasVendidos()
        {
            try
            {
                var productosMasVendidos = await _context.Transacciones
                    .Where(t => t.TipoTransaccion == "Ventas" && t.IdVenta != null)
                    .GroupBy(t => t.IdProducto)
                    .Select(g => new
                    {
                        ProductoId = g.Key,
                        CantidadVendida = Math.Abs(g.Sum(t => t.Cantidad ?? 0)), // Valor absoluto porque son negativos
                        NombreProducto = g.FirstOrDefault().IdProductoNavigation.NombreProducto
                    })
                    .Where(p => p.CantidadVendida > 0)
                    .OrderByDescending(p => p.CantidadVendida)
                    .Take(5)
                    .ToListAsync();

                return Json(productosMasVendidos);
            }
            catch (Exception ex)
            {
                return Json(new List<object>());
            }
        }
    }
}



/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO Y CONEXIONES:
Este controlador genera las estadisticas clave para la pantalla principal. Realiza calculos 
en tiempo real sobre ventas, ingresos y stock de productos. Su funcion es alimentar los 
graficos y tarjetas de resumen con datos procesados (ventas de los ultimos 7 dias, 
productos mas vendidos y totales generales).

CONEXIONES CLAVE:

1. CAPA DAL (Acceso a Datos):
   - FarmaciaTroyaContext: Se conecta directamente al contexto de la base de datos para 
     ejecutar consultas LINQ rapidas y obtener totales de ventas, productos y marcas.

2. CAPA ENTITY (Entidades):
   - Ventas, Productos, Transacciones: Consulta estas tablas para agrupar informacion 
     financiera y de inventario.

3. FRONTEND (Graficos y JS):
   - chart-bar-demo.js y chart-pie-demo.js: Los metodos de este controlador (JSON) 
     entregan los datos que estos archivos JS necesitan para dibujar las graficas.
   - DashBoard/Index.cshtml: Es la vista donde se muestran las tarjetas de resumen.

4. LOGICA DE NEGOCIO:
   - A diferencia de otros controladores, este realiza calculos internos (GroupBy, Sum) 
     para optimizar la visualizacion de indicadores de rendimiento (KPIs).
********************************************************************************************
*/