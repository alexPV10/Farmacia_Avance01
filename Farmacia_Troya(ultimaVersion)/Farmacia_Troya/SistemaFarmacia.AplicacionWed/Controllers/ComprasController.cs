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
            // Retornamos la lista mapeada si es necesario o directamente el objeto data
            return Ok(new { data = lista });
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMCompra modelo)
        {
            GenericResponse<VMCompra> gResponse = new GenericResponse<VMCompra>();
            try
            {
                // Mapeo de la Vista al DTO de lógica de negocio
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

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id)
        {
            GenericResponse<bool> gResponse = new GenericResponse<bool>();
            try
            {
                gResponse.Estado = await _compraService.Eliminar(id);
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



/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO Y CONEXIONES:
Punto de entrada para la gestion de mercancia. Recibe datos de la vista, usa AutoMapper 
para transformarlos en "CompraRequestDto" y los envia al servicio. Maneja el ciclo de 
vida completo: listar, crear, editar y eliminar compras.

CONEXIONES CLAVE:
1. ICompraService (BLL): Ejecuta la logica para afectar stock y costos.
2. CompraRequestDto (BLL.Models): Formato intermedio usado para enviar datos al servicio.
3. AutoMapperProfile (Utilidades): Realiza la conversion entre ViewModels y DTOs.
4. GenericResponse (Utilidades): Envoltorio estandar para responder al JavaScript.
********************************************************************************************
*/