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

        // --- MÉTODOS PARA EL PERFIL DE USUARIO ---

        [HttpPut]
        public async Task<IActionResult> EditarPerfil([FromBody] VMUsuario modelo)
        {
            GenericResponse<bool> gResponse = new GenericResponse<bool>();
            try
            {
                // Obtenemos el usuario actual de la base de datos por su ID
                Usuario usuario = await _usuarioService.ObtenerporId(modelo.IdUsuario);

                if (usuario != null)
                {
                    usuario.Correo = modelo.Correo;
                    usuario.Telefono = modelo.Telefono;

                    // Solo actualizamos estos campos específicos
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

                // Llamamos al servicio BLL que ya tienes implementado
                bool resultado = await _usuarioService.CambiarContrasenaAsync(idUsuario, claveActual, claveNueva);

                gResponse.Estado = resultado;
                gResponse.Mensaje = resultado ? "" : "La contraseña actual es incorrecta o no se pudo actualizar";
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }


        // --- MÉTODOS DE ADMINISTRACIÓN (CRUD) ---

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
            GenericResponse<VMUsuario> gResponse = new GenericResponse<VMUsuario>();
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

                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMUsuario>(usuarioCreado);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMUsuario modelo)
        {
            GenericResponse<VMUsuario> gResponse = new GenericResponse<VMUsuario>();
            try
            {
                bool resultado = await _usuarioService.Editar(_mapper.Map<Usuario>(modelo));
                gResponse.Estado = resultado;
                if (resultado) gResponse.objeto = modelo;
                else gResponse.Mensaje = "No se pudo editar el usuario";
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idUsuario)
        {
            GenericResponse<string> gResponse = new GenericResponse<string>();
            try
            {
                gResponse.Estado = await _usuarioService.Eliminar(idUsuario);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }
    }
}



/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO:
Gestiona todo lo relacionado con el personal de la farmacia. Tiene dos tareas principales:
1. Autogestion: Permite que el usuario logueado cambie su perfil y su contraseña.
2. Administracion: Permite crear, editar, listar y eliminar empleados, asignandoles 
   un cargo especifico (como Administrador o Vendedor).

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IUsuarioService (BLL):
   - Es el encargado de la logica de seguridad, como guardar nuevos usuarios y 
     validar el cambio de contraseñas.

2. ICargoService (BLL):
   - Se conecta para traer la lista de puestos disponibles (Cargos) y poder 
     asignarlos a los empleados en los formularios.

3. FarmaciaTroyaContext (DAL):
   - Se usa directamente para listar usuarios junto con su cargo (usando Include), 
     lo que permite mostrar el nombre del puesto en lugar de solo un numero.

4. VMUsuario y VMcargo (ViewModels):
   - Son los moldes que transportan la informacion del empleado y su puesto 
     hacia la pagina web de forma segura.

5. Newtonsoft.Json:
   - Se utiliza especificamente en el cambio de contraseña para leer los datos 
     dinamicos que llegan desde el navegador.

6. AutoMapper:
   - Traduce los datos entre los modelos de la vista y las entidades de la base de datos.
********************************************************************************************
*/