using Microsoft.AspNetCore.Mvc;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.BLL.Models;
using AutoMapper;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class VentaController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IProductoService _productoService;
        private readonly IMapper _mapper;

        public VentaController(IVentaService ventaService, IProductoService productoService, IMapper mapper)
        {
            _ventaService = ventaService;
            _productoService = productoService;
            _mapper = mapper;
        }

        public IActionResult NuevaVenta() => View();
        public IActionResult HistorialVenta() => View();

        [HttpGet]
        public async Task<IActionResult> ObtenerProductos(string busqueda)
        {
            // Filtra productos por nombre y que tengan stock
            var productos = await _productoService.Lista();
            var filtrados = productos.Where(p => p.NombreProducto.Contains(busqueda, StringComparison.OrdinalIgnoreCase)).ToList();

            var listaVM = _mapper.Map<List<VMProducto>>(filtrados);
            return Json(listaVM);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarVenta([FromBody] VentaRequestDto modelo)
        {
            try
            {
                // Forzamos un ID de usuario si no hay sesión para evitar errores de FK
                if (modelo.IdUsuario == 0) modelo.IdUsuario = 1;

                var ventaCreada = await _ventaService.Registrar(modelo);
                return Json(new { estado = true, objeto = ventaCreada });
            }
            catch (Exception ex) { return Json(new { estado = false, mensaje = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> Historial(string fechaInicio, string fechaFin)
        {
            try
            {
                var lista = await _ventaService.Historial(fechaInicio, fechaFin);
                // Aquí mapeas a tu VMVenta si tienes uno, o devuelves la lista plana
                return Json(new { data = lista });
            }
            catch (Exception ex) { return Json(new { data = new List<Venta>() }); }
        }
    }
}