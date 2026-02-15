using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class PresentacionesController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IPresentacionService _presentacionService;

        public PresentacionesController(IMapper mapper, IPresentacionService presentacionService)
        {
            _mapper = mapper;
            _presentacionService = presentacionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            try
            {
                List<VMPresentacione> vmPresentacionLista = _mapper.Map<List<VMPresentacione>>(await _presentacionService.Lista());
                return StatusCode(StatusCodes.Status200OK, new { data = vmPresentacionLista });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { data = new List<VMPresentacione>(), mensaje = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMPresentacione modelo)
        {
            GenericResponse<VMPresentacione> gResponse = new GenericResponse<VMPresentacione>();
            try
            {
                Presentacione entidad = await _presentacionService.Crear(_mapper.Map<Presentacione>(modelo));
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMPresentacione>(entidad);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMPresentacione modelo)
        {
            GenericResponse<VMPresentacione> gResponse = new GenericResponse<VMPresentacione>();
            try
            {
                Presentacione entidad = await _presentacionService.Editar(_mapper.Map<Presentacione>(modelo));
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMPresentacione>(entidad);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idPresentacion)
        {
            GenericResponse<string> gResponse = new GenericResponse<string>();
            try
            {
                gResponse.Estado = await _presentacionService.Eliminar(idPresentacion);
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
Gestiona las formas farmaceuticas (Tabletas, Jarabes, etc.). Este archivo es el punto de 
contacto entre el navegador del usuario y la logica interna del sistema. Recibe datos, 
los valida y devuelve respuestas estandarizadas.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IPresentacionService e Interfaz: 
   - El controlador llama a la Interfaz para pedir cambios. Esta a su vez activa a 
     "PresentacionService.cs", donde se decide si la operacion es permitida.

2. IGenericRepository (DAL): 
   - Aunque el controlador no lo ve directamente, el servicio lo usa para hablar con 
     SQL Server. Es el encargado de hacer el INSERT, UPDATE o DELETE real.

3. Presentacione (Entity): 
   - Es el "molde" real de la base de datos. Se usa para que el sistema sepa 
     exactamente que columnas afectar en la tabla de SQL.

4. VMPresentacione (ViewModel): 
   - Es el "molde" de la vista. Se usa para mostrar la informacion en las tablas 
     web de forma segura y ligera, sin exponer toda la base de datos.

5. AutoMapper: 
   - Crucial aqui. Convierte el VMPresentacione que viene de la web en una 
     Presentacione (Entity) que el servicio y el repositorio puedan guardar.
********************************************************************************************
*/