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

        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(VMUsuarioLogin modelo)
        {
            Usuario usuarioEncontrado = await _usuarioServicio.ValidarCrendenciales(modelo.Correo, modelo.Clave);

            if (usuarioEncontrado == null)
            {
                ViewData["Mensaje"] = "Correo o contraseña incorrectos";
                return View();
            }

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
            // 1. Cerrar sesión
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 2. 🔥 FORZAR QUE EL NAVEGADOR NO GUARDE CACHÉ 🔥
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            // 3. Redirigir al login
            return RedirectToAction("Login", "Acceso");
        }
    }
}


/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO Y CONEXIONES - ACCESO CONTROLLER

DESCRIPCION:
Este controlador gestiona el ingreso y salida de usuarios del sistema FarmaciaTroya. 
Utiliza autenticacion por Cookies para mantener la sesion activa y protege el acceso 
redirigiendo a los usuarios no autenticados hacia la pantalla de Login.

CONEXIONES CON OTROS ARCHIVOS:

1. CAPA BLL (Interfaz):
   - IUsuarioService: Se conecta con este archivo para usar el metodo "ValidarCrendenciales".
     Es el que procesa la busqueda del usuario y la verificacion de la contraseña.

2. CAPA MODELS (ViewModels):
   - VMUsuarioLogin: Utiliza esta clase para recibir el Correo, la Clave y el estado 
     de "MantenerSesion" desde el formulario de la vista.

3. CAPA ENTITY (Entidades):
   - Usuario: Es la entidad que recibe desde el servicio. De aqui extrae los datos 
     para los Claims (ID, Nombre, Email, FotoUrl) y la navegacion "IdCargoNavigation" 
     para obtener el nombre del cargo/rol.

4. CONFIGURACION (Program.cs):
   - Se conecta logicamente con las politicas definidas en Program.cs, como el 
     "LoginPath" (/Acceso/Login) y el tiempo de expiracion de la cookie (20 minutos).

5. FLUJO DE NAVEGACION:
   - Login (GET): Si el usuario ya esta autenticado, lo manda directo al Index de Home.
   - Login (POST): Si los datos son validos, crea la cookie y lo manda al Index de Home.
   - Salir: Limpia la cookie, borra el cache del navegador y regresa al Login.

6. CAPA WEB (Vistas y Scripts):
   - Views/Acceso/Login.cshtml: Es la interfaz donde el usuario ingresa sus datos.
   - HomeController: Es el destino al que se redirige al usuario una vez que el acceso es 
     concedido.
********************************************************************************************
*/