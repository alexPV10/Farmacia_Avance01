using Microsoft.AspNetCore.Mvc;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using AutoMapper;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IMapper _mapper;

        public ProductoController(IProductoService productoService, IMapper mapper)
        {
            _productoService = productoService;
            _mapper = mapper;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var listaDto = await _productoService.Lista();
            // El DTO ya trae Cantidad y Precio calculados desde BLL
            var listaVM = _mapper.Map<List<VMProducto>>(listaDto);
            return Json(new { data = listaVM });
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMProducto modelo)
        {
            GenericResponse<VMProducto> gResponse = new GenericResponse<VMProducto>();
            try
            {
                var entidad = _mapper.Map<Producto>(modelo);
                var productoCreado = await _productoService.Crear(entidad);
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMProducto>(productoCreado);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Json(gResponse);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMProducto modelo)
        {
            GenericResponse<VMProducto> gResponse = new GenericResponse<VMProducto>();
            try
            {
                var entidad = _mapper.Map<Producto>(modelo);
                var editado = await _productoService.Editar(entidad);
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMProducto>(editado);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Json(gResponse);
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idProducto)
        {
            try
            {
                bool respuesta = await _productoService.Eliminar(idProducto);
                return Json(new { estado = respuesta });
            }
            catch (Exception ex)
            {
                return Json(new { estado = false, mensaje = ex.Message });
            }
        }
    }
}


/* RESUMEN:
   Este controlador actúa como el administrador del catálogo de productos. 
   Se encarga de procesar las solicitudes para listar, crear, editar o dar de baja 
   los medicamentos e insumos de la farmacia. 

   CARACTERÍSTICAS CLAVE:
   - Coordina con el Servicio de Productos (BLL) para validar la información.
   - Utiliza 'AutoMapper' para separar la lógica de base de datos de la lógica de visualización.
   - Entrega la lista de productos necesaria para llenar los selectores en otros módulos (como Compras).
*/