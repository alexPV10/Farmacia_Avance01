// SistemaFarmacia.AplicacionWed/Controllers/NegocioController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    [Authorize]
    public class NegocioController : Controller
    {
        private readonly INegocioService _negocioService;
        private readonly IUsuarioService _usuarioService;

        public NegocioController(
            INegocioService negocioService,
            IUsuarioService usuarioService)
        {
            _negocioService = negocioService;
            _usuarioService = usuarioService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            try
            {
                var datos = await _negocioService.Obtener();

                if (datos == null || datos.IdNegocio == 0)
                {
                    return Ok(new
                    {
                        nombreComercial = "",
                        razonSocial = "",
                        nit = "",
                        nrc = "",
                        correo = "",
                        telefono = "",
                        direccion = "",
                        giro = "",
                        impuesto = 13,
                        fechaActualizacion = (DateTime?)null,
                        nombreActualizadoPor = ""
                    });
                }

                return Ok(new
                {
                    datos.IdNegocio,
                    datos.NombreComercial,
                    datos.RazonSocial,
                    datos.Nit,
                    datos.Nrc,
                    datos.Correo,
                    datos.Telefono,
                    datos.Direccion,
                    datos.Giro,
                    datos.Impuesto,
                    datos.FechaActualizacion,
                    datos.NombreActualizadoPor
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    estado = false,
                    mensaje = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] NegocioDto modelo)
        {
            try
            {
                if (modelo == null)
                {
                    return BadRequest(new
                    {
                        estado = false,
                        mensaje = "No se recibieron datos"
                    });
                }

                // Obtener la contraseña del header
                Request.Headers.TryGetValue("Password", out var passwordHeader);
                string passwordIngresada = passwordHeader.ToString();

                if (string.IsNullOrEmpty(passwordIngresada))
                {
                    return BadRequest(new
                    {
                        estado = false,
                        mensaje = "Debe ingresar su contraseña para confirmar los cambios"
                    });
                }

                // Obtener ID del usuario logueado
                var idUsuarioClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idUsuarioClaim) || !int.TryParse(idUsuarioClaim, out int idUsuario))
                {
                    return Unauthorized(new
                    {
                        estado = false,
                        mensaje = "Usuario no autenticado"
                    });
                }

                // ✅ CORREGIDO: Usar el método que SÍ existe
                bool passwordValida = await _usuarioService.ValidarContrasenaPorId(idUsuario, passwordIngresada);
                if (!passwordValida)
                {
                    return BadRequest(new
                    {
                        estado = false,
                        mensaje = "Contraseña incorrecta. No se guardaron los cambios."
                    });
                }

                var resultado = await _negocioService.Guardar(modelo, idUsuario);

                return Ok(new
                {
                    estado = resultado.Estado,
                    mensaje = resultado.Mensaje,
                    objeto = resultado.Objeto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    estado = false,
                    mensaje = $"Error interno: {ex.Message}"
                });
            }
        }
    }
}