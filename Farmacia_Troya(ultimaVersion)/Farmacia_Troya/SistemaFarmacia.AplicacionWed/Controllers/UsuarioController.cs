using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Newtonsoft.Json;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;
using SistemaFarmacia.DAL.DBContext;
using Microsoft.EntityFrameworkCore;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly ICargoService _cargoService;
        private readonly IMapper _mapper;
        private readonly FarmaciaTroyaContext _context;

        public UsuarioController(IUsuarioService usuarioService, ICargoService cargoService, IMapper mapper, FarmaciaTroyaContext context)
        {
            _usuarioService = usuarioService;
            _cargoService = cargoService;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPut]
        public async Task<IActionResult> EditarPerfil([FromBody] VMUsuario modelo)
        {
            GenericResponse<bool> gResponse = new GenericResponse<bool>();
            try
            {
                Usuario usuario = await _usuarioService.ObtenerporId(modelo.IdUsuario);
                if (usuario != null)
                {
                    usuario.Correo = modelo.Correo;
                    usuario.Telefono = modelo.Telefono;
                    gResponse.Estado = await _usuarioService.Editar(usuario);
                }
                else
                {
                    gResponse.Estado = false;
                    gResponse.Mensaje = "Usuario no encontrado";
                }
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpPost]
        public async Task<IActionResult> CambiarContrasena([FromBody] dynamic data)
        {
            GenericResponse<bool> gResponse = new GenericResponse<bool>();
            try
            {
                string json = data.ToString();
                var obj = JsonConvert.DeserializeObject<dynamic>(json);
                int idUsuario = (int)obj.idUsuario;
                string claveActual = (string)obj.contrasenaActual;
                string claveNueva = (string)obj.nuevaContrasena;

                bool resultado = await _usuarioService.CambiarContrasenaAsync(idUsuario, claveActual, claveNueva);
                gResponse.Estado = resultado;
                gResponse.Mensaje = resultado ? "" : "La contraseña actual es incorrecta";
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpGet]
        public async Task<IActionResult> ListaCargo()
        {
            var listaCargos = await _cargoService.Listar();
            var VMcargo = _mapper.Map<List<VMcargo>>(listaCargos);
            return StatusCode(StatusCodes.Status200OK, new { data = VMcargo });
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var usuarios = await _context.Usuarios
                  .Include(u => u.IdCargoNavigation)
                  .Select(u => new
                  {
                      u.IdUsuario,
                      u.NombreUsuario,
                      u.ApellidoUsuario,
                      u.Telefono,
                      u.Correo,
                      u.IdCargo,
                      u.FotoUrl,
                      NombreCargo = u.IdCargoNavigation.cargo
                  })
                  .ToListAsync();
            return Ok(new { data = usuarios });
        }



        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMUsuario modelo)
        {
            try
            {
                Usuario nuevoUsuario = new Usuario
                {
                    NombreUsuario = modelo.NombreUsuario,
                    ApellidoUsuario = modelo.ApellidoUsuario,
                    Telefono = modelo.Telefono,
                    Correo = modelo.Correo,
                    IdCargo = modelo.IdCargo,
                    FotoUrl = modelo.FotoUrl
                };

                Usuario usuarioCreado = await _usuarioService.Crear(nuevoUsuario);

                var vmResultado = new VMUsuario
                {
                    IdUsuario = usuarioCreado.IdUsuario,
                    NombreUsuario = usuarioCreado.NombreUsuario,
                    ApellidoUsuario = usuarioCreado.ApellidoUsuario,
                    Telefono = usuarioCreado.Telefono,
                    Correo = usuarioCreado.Correo,
                    IdCargo = usuarioCreado.IdCargo,
                    FotoUrl = usuarioCreado.FotoUrl,
                    ContrasenaTemporal = usuarioCreado.ContrasenaTemporal
                };

                var cargo = await _context.Cargos.FindAsync(modelo.IdCargo);
                vmResultado.NombreCargo = cargo?.cargo ?? "";

                return Ok(new
                {
                    estado = true,
                    objeto = vmResultado,
                    contrasenaTemporal = usuarioCreado.ContrasenaTemporal // ← Propiedad extra por seguridad
                });
            }
            catch (Exception ex)
            {
                return Ok(new { estado = false, mensaje = ex.Message });
            }
        }


        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMUsuario modelo)
        {
            try
            {
                Usuario usuarioEditar = _mapper.Map<Usuario>(modelo);
                bool resultado = await _usuarioService.Editar(usuarioEditar);

                if (resultado)
                {
                    string nombreCargo = await _context.Cargos
                        .Where(c => c.IdCargo == modelo.IdCargo)
                        .Select(c => c.cargo)
                        .FirstOrDefaultAsync() ?? "";

                    var objetoRespuesta = new
                    {
                        idUsuario = modelo.IdUsuario,
                        nombreUsuario = modelo.NombreUsuario,
                        apellidoUsuario = modelo.ApellidoUsuario,
                        telefono = modelo.Telefono,
                        correo = modelo.Correo,
                        idCargo = modelo.IdCargo,
                        fotoUrl = modelo.FotoUrl,
                        nombreCargo = nombreCargo
                    };

                    return Ok(new { estado = true, objeto = objetoRespuesta });
                }
                else
                {
                    return Ok(new { estado = false, mensaje = "No se pudo editar el usuario" });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { estado = false, mensaje = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idUsuario)
        {
            try
            {
                bool resultado = await _usuarioService.Eliminar(idUsuario);
                return Ok(new { estado = resultado });
            }
            catch (Exception ex)
            {
                return Ok(new { estado = false, mensaje = ex.Message });
            }
        }
    }
}