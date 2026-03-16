using Microsoft.AspNetCore.Mvc;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using AutoMapper;
using SistemaFarmacia.Entity;
using SistemaFarmacia.BLL.Models;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext; // Agregar este using
using Microsoft.EntityFrameworkCore; // Agregar este using

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IMapper _mapper;
        private readonly FarmaciaTroyaContext _context;

        public ProductoController(
            IProductoService productoService,
            IMapper mapper,
            FarmaciaTroyaContext context) // AGREGAR ESTE PARÁMETRO
        {
            _productoService = productoService;
            _mapper = mapper;
            _context = context; // ASIGNARLO AQUÍ
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var listaDto = await _productoService.Lista();
            var listaVM = _mapper.Map<List<VMProducto>>(listaDto);
            return Json(new { data = listaVM });
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerPrecioActual(int idProducto)
        {
            try
            {
                var precioProducto = await _context.PrecioProductos
                    .Where(pp => pp.IdProducto == idProducto)
                    .OrderByDescending(pp => pp.IdPrecioProducto)
                    .FirstOrDefaultAsync();

                if (precioProducto == null)
                {
                    Console.WriteLine($"No se encontró precio para producto ID: {idProducto}");
                    return Json(new { idPrecioProducto = 0, precio = 0m });
                }

                Console.WriteLine($"Precio encontrado: Producto={idProducto}, IdPrecioProducto={precioProducto.IdPrecioProducto}, Precio={precioProducto.Precio}");
                return Json(new
                {
                    idPrecioProducto = precioProducto.IdPrecioProducto,
                    precio = precioProducto.Precio
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerPrecioActual: {ex.Message}");
                return Json(new { idPrecioProducto = 0, precio = 0m });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerProductos(string busqueda)
        {
            try
            {
                var listaDto = await _productoService.Lista();

                // FORMATO CORRECTO PARA SELECT2
                var resultado = listaDto
                    .Where(p => p.NombreProducto.Contains(busqueda ?? "", StringComparison.OrdinalIgnoreCase))
                    .Select(p => new {
                        id = p.IdProducto,           // Select2 necesita "id"
                        text = p.NombreProducto,     // Select2 necesita "text"
                        precio = p.Precio ?? 0,
                        stock = p.Cantidad ?? 0      // Agregar stock para validación
                    }).ToList();

                return Json(resultado);
            }
            catch (Exception ex)
            {
                return Json(new List<object>()); // Retorna lista vacía si hay error
            }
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




/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO:
Es el controlador mas complejo y vital del sistema. Gestiona el ciclo de vida de los 
productos, integrando informacion de marcas, presentaciones, precios y existencias. 
Permite que el resto del sistema (Ventas y Compras) tenga datos precisos y actualizados.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IProductoService (BLL): 
   - Realiza las operaciones de guardado y edicion, aplicando las reglas de negocio 
     antes de tocar la base de datos.

2. FarmaciaTroyaContext (DAL): 
   - Se conecta directamente para consultas de alto rendimiento, como extraer el 
     precio mas reciente de la tabla "PrecioProductos" sin intermediarios.

3. Producto y PrecioProducto (Entities): 
   - Son las tablas reales de SQL. El controlador las usa para buscar la informacion 
     financiera y descriptiva de cada medicamento.

4. VMProducto, VMMarca y VMPresentacione (ViewModels): 
   - El controlador los utiliza mediante AutoMapper para "armar" un objeto completo 
     que el usuario pueda entender (mostrando nombres en lugar de simples IDs).

5. AutoMapper (Utilidades): 
   - Crucial para traducir las entidades complejas de la base de datos a modelos 
     de vista simples que cargan rapido en el navegador.

6. GenericResponse (Utilidades): 
   - Estandariza las respuestas de exito o error para que el frontend pueda 
     mostrar notificaciones claras al usuario.

7. Select2 / JavaScript (Web): 
   - El metodo "ObtenerProductos" sirve especificamente para que los buscadores 
     de la web puedan filtrar productos por nombre en tiempo real mientras se escribe.
********************************************************************************************
*/