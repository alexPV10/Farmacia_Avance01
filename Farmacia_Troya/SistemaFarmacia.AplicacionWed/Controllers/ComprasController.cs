using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ComprasController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ICompraService _compraService;

        public ComprasController(IMapper mapper, ICompraService compraService)
        {
            _mapper = mapper;
            _compraService = compraService;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _compraService.Lista();
            return Ok(new { data = lista });
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMCompra modelo)
        {
            GenericResponse<VMCompra> gResponse = new GenericResponse<VMCompra>();
            try
            {
                CompraRequestDto request = _mapper.Map<CompraRequestDto>(modelo);
                Compra registrada = await _compraService.Crear(request);
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMCompra>(registrada);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Ok(gResponse);
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id) // Cambiado de idCompra a id
        {
            GenericResponse<string> gResponse = new GenericResponse<string>();
            try
            {
                // Pasamos el 'id' al servicio
                gResponse.Estado = await _compraService.Eliminar(id);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Ok(gResponse);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMCompra modelo)
        {
            GenericResponse<VMCompra> gResponse = new GenericResponse<VMCompra>();
            try
            {
                CompraRequestDto request = _mapper.Map<CompraRequestDto>(modelo);
                Compra editada = await _compraService.Editar(request);
                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMCompra>(editada);
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Ok(gResponse);
        }
    }
}





/* RESUMEN:
   Este controlador es el encargado de gestionar todas las transacciones de ingreso de mercancía. 
   Su función principal es recibir los datos de nuevas compras (o ediciones) desde la vista, 
   transformarlos mediante 'AutoMapper' a un formato que el sistema entienda (DTOs) y enviarlos 
   al servicio de compras para afectar el inventario y los registros financieros.
   
   CARACTERÍSTICAS CLAVE:
   - Centraliza las peticiones de la tabla de historial de compras.
   - Maneja la lógica de guardado y actualización de lotes y precios de costo.
   - Retorna respuestas estandarizadas para que el JavaScript muestre alertas de éxito o error.
*/