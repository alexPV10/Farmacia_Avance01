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


/* RESUMEN:
   Este controlador gestiona las diferentes formas farmacéuticas (Tabletas, Jarabes, Cremas, etc.).
   Coordina con 'IPresentacionService' para el mantenimiento de estos tipos, permitiendo 
   una clasificación estandarizada de los productos en el inventario.
   
   CARACTERÍSTICAS CLAVE:
   - Responde a las peticiones AJAX de DataTables mediante el método 'Lista'.
   - Asegura la integridad de los datos transformando entidades a ViewModels para el frontend.
   - Implementa los verbos HTTP estándar (GET, POST, PUT, DELETE) para un CRUD completo.
*/