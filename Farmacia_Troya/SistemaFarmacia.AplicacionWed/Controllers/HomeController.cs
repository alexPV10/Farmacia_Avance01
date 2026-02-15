using Microsoft.AspNetCore.Mvc;
using SistemaFarmacia.AplicacionWed.Models;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUsuarioService _usuarioServicio;
        private readonly FarmaciaTroyaContext _context; // Agregar esto

        // Modificar constructor para incluir el contexto
        public HomeController(
            ILogger<HomeController> logger,
            IUsuarioService usuarioServicio,
            FarmaciaTroyaContext context) // Agregar este parámetro
        {
            _logger = logger;
            _usuarioServicio = usuarioServicio;
            _context = context; // Asignar
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Perfil()
        {
            return View();
        }

        // ============================================
        // MÉTODOS NUEVOS PARA EL DASHBOARD DE INICIO
        // ============================================

        [HttpGet]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
            try
            {
                var hoy = DateTime.Today;

                // 1. Productos activos (con stock > 0)
                var totalProductosActivos = await _context.Productos
                    .Where(p => p.Transacciones.Sum(t => t.Cantidad ?? 0) > 0)
                    .CountAsync();

                // 2. Productos con stock bajo (menos de 10 unidades) - CORREGIDO
                var productosStockBajo = await _context.Productos
                    .Select(p => new
                    {
                        Producto = p,
                        StockActual = p.Transacciones.Sum(t => t.Cantidad ?? 0)
                    })
                    .Where(x => x.StockActual > 0 && x.StockActual <= 10)
                    .CountAsync();

                // 3. Ventas de hoy
                var ventasHoy = await _context.Ventas
                    .Where(v => v.FechaHoraVenta.Value.Date == hoy)
                    .CountAsync();

                // 4. Ingresos de hoy
                var ingresosHoy = await _context.Ventas
                    .Where(v => v.FechaHoraVenta.Value.Date == hoy)
                    .SumAsync(v => v.TotalVenta ?? 0);

                return Json(new
                {
                    totalProductosActivos,
                    productosStockBajo,
                    ventasHoy,
                    ingresosHoy
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo estadísticas");
                return Json(new
                {
                    totalProductosActivos = 0,
                    productosStockBajo = 0,
                    ventasHoy = 0,
                    ingresosHoy = 0
                });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerProductosStockBajo()
        {
            try
            {
                var productos = await _context.Productos
                    .Where(p => p.Transacciones.Sum(t => t.Cantidad ?? 0) > 0)
                    .Select(p => new
                    {
                        p.IdProducto,
                        p.NombreProducto,
                        StockActual = p.Transacciones.Sum(t => t.Cantidad ?? 0),
                        StockMinimo = 10 // Valor fijo por ahora
                    })
                    .Where(p => p.StockActual <= p.StockMinimo)
                    .OrderBy(p => p.StockActual)
                    .Take(6) // Limitar a 6 productos para la vista
                    .ToListAsync();

                return Json(productos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo productos con stock bajo");
                return Json(new List<object>());
            }
        }

        // ============================================
        // MÉTODOS EXISTENTES (NO MODIFICAR)
        // ============================================

        [HttpPost]
        public async Task<IActionResult> CambiarClave([FromBody] VMCambiarClave modelo)
        {
            try
            {
                string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

                bool resultado = await _usuarioServicio.CambiarContrasenaAsync(
                    int.Parse(idUsuario),
                    modelo.ClaveActual,
                    modelo.ClaveNueva
                );

                if (resultado)
                    return StatusCode(StatusCodes.Status200OK, new { estado = true });
                else
                    return StatusCode(StatusCodes.Status200OK, new { estado = false, mensaje = "La contraseña actual es incorrecta" });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { estado = false, mensaje = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GuardarPerfil([FromBody] VMUsuario modelo)
        {
            try
            {
                string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Usuario usuarioActual = await _usuarioServicio.ObtenerporId(int.Parse(idUsuario));

                usuarioActual.Correo = modelo.Correo;
                usuarioActual.Telefono = modelo.Telefono;

                bool resultado = await _usuarioServicio.Editar(usuarioActual);

                return StatusCode(StatusCodes.Status200OK, new { estado = resultado });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { estado = false, mensaje = ex.Message });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}




/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO:
Es el controlador principal tras iniciar sesion. Gestiona la pagina de inicio (Dashboard) 
mostrando alertas de stock bajo y ventas del dia. Tambien permite al usuario 
administrar su perfil personal, como actualizar su telefono, correo o cambiar su clave
(Disponible solo para administradores).

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. FarmaciaTroyaContext (DAL): 
   - Lo usa para calcular en tiempo real cuantas ventas se han hecho hoy y que 
     productos estan a punto de agotarse (stock menor a 10).

2. IUsuarioService (BLL): 
   - Se conecta para validar la clave actual del usuario antes de permitir un cambio 
     y para actualizar los datos personales en la base de datos.

3. VMUsuario y VMCambiarClave (ViewModels): 
   - Son los moldes que transportan la informacion desde los formularios de perfil 
     hacia el controlador de forma segura.

4. Claims (Seguridad): 
   - Utiliza "User.FindFirstValue" para saber exactamente que usuario esta conectado 
     sin tener que pedirle su ID nuevamente.

5. Home/Index.cshtml y Home/Perfil.cshtml (Vistas): 
   - Son las interfaces graficas que muestran los graficos de stock y los formularios 
     de edicion de perfil.
********************************************************************************************
*/

