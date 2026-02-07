using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class AccesoController : Controller
    {
        private readonly IUsuarioService _usuarioServicio;

        public AccesoController(IUsuarioService usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        // Este es para cargar la página (GET)
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        // Este es para procesar el formulario (POST)
        [HttpPost]
        public async Task<IActionResult> Login(VMUsuarioLogin modelo)
        {
            // ValidarCredenciales ahora incluye "IdCargoNavigation" internamente
            Usuario usuarioEncontrado = await _usuarioServicio.ValidarCrendenciales(modelo.Correo, modelo.Clave);

            if (usuarioEncontrado == null)
            {
                ViewData["Mensaje"] = "Correo o contraseña incorrectos";
                return View();
            }

            // IMPORTANTE: Obtenemos el nombre del cargo desde la base de datos
            string nombreCargo = usuarioEncontrado.IdCargoNavigation?.cargo ?? "Sin Cargo";

            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, usuarioEncontrado.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuarioEncontrado.NombreUsuario ?? ""),
                new Claim(ClaimTypes.Email, usuarioEncontrado.Correo ?? ""),
                new Claim(ClaimTypes.MobilePhone, usuarioEncontrado.Telefono ?? ""),
                new Claim(ClaimTypes.Role, nombreCargo),
                new Claim("NombreCompleto", $"{usuarioEncontrado.NombreUsuario} {usuarioEncontrado.ApellidoUsuario}"),
                new Claim("FotoUrl", usuarioEncontrado.FotoUrl ?? "")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = modelo.MantenerSesion
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Acceso");
        }
    }
}


/* 
   Gestiona el ciclo de vida de la sesión del usuario. 
   Valida credenciales contra la base de datos y utiliza Claims para almacenar 
   la información del usuario (Nombre, Rol, Foto) en una cookie de autenticación segura. 
   Controla el acceso denegando la entrada al Login si ya existe una sesión activa 
   y permite el cierre de sesión mediante SignOutAsync.
*/