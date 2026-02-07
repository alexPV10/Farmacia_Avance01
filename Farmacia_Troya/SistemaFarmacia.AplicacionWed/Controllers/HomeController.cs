using Microsoft.AspNetCore.Mvc;
using SistemaFarmacia.AplicacionWed.Models;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SistemaFarmacia.BLL.Interfaces; // Necesario para el servicio
using SistemaFarmacia.Entity; // Necesario para la entidad Usuario
using SistemaFarmacia.AplicacionWed.Models.ViewModels; // Asegúrate de tener un VM para los datos que recibes

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUsuarioService _usuarioServicio;

        public HomeController(ILogger<HomeController> logger, IUsuarioService usuarioServicio)
        {
            _logger = logger;
            _usuarioServicio = usuarioServicio;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Perfil()
        {
            return View();
        }

        // METODO PARA ACTUALIZAR CONTRASEÑA
        [HttpPost]
        public async Task<IActionResult> CambiarClave([FromBody] VMCambiarClave modelo)
        {
            try
            {
                // Obtenemos el ID del usuario logueado desde sus Claims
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

        // METODO PARA GUARDAR CORREO Y TELEFONO (Solo Admin según tu lógica de JS)
        [HttpPost]
        public async Task<IActionResult> GuardarPerfil([FromBody] VMUsuario modelo)
        {
            try
            {
                string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Obtenemos el usuario actual para no perder sus otros datos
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