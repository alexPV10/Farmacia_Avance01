using Microsoft.AspNetCore.Mvc;

using AutoMapper;
using Newtonsoft.Json;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;
//using sistemaFarmacia.DAL.Implementacion;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.BLL.Implementacion;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IProveedorService _proveedorService;

        public ProveedoresController(IMapper mapper, IProveedorService proveedorService)
        {
            _mapper = mapper;
            _proveedorService = proveedorService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<VMProveedores> vmProveedores = _mapper.Map<List<VMProveedores>>(await _proveedorService.Lista());
            return StatusCode(StatusCodes.Status200OK, new { data = vmProveedores });

        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMProveedores modelo)
        {
            GenericResponse<VMProveedores> gResponse = new GenericResponse<VMProveedores>();

            try
            {
                Proveedore proveedore_creado = await _proveedorService.Crear(_mapper.Map<Proveedore>(modelo));
                modelo = _mapper.Map<VMProveedores>(proveedore_creado);

                gResponse.Estado = true;
                gResponse.objeto = modelo;


            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }

            return StatusCode(StatusCodes.Status200OK, gResponse);
        }
        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] VMProveedores modelo)
        {
            GenericResponse<VMProveedores> gResponse = new GenericResponse<VMProveedores>();

            try
            {
                Proveedore proveedore_editado = await _proveedorService.Editar(_mapper.Map<Proveedore>(modelo));
                modelo = _mapper.Map<VMProveedores>(proveedore_editado);

                gResponse.Estado = true;
                gResponse.objeto = modelo;

            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;

            }

            return StatusCode(StatusCodes.Status200OK, gResponse);

        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idProveedor)
        {
            GenericResponse<String> gResponse = new GenericResponse<string>();
            try
            {
                gResponse.Estado = await _proveedorService.Eliminar(idProveedor);

            }catch (Exception ex)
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
Este controlador administra el directorio de empresas o personas que surten de productos.
Se encarga de capturar sus datos de contacto y comerciales para que 
puedan ser utilizados posteriormente en el registro de compras y precios de productos.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IProveedorService (BLL): 
   - Es el enlace con la capa de negocio. El controlador le entrega los datos para 
     que el servicio aplique validaciones antes de guardarlos.

2. Proveedore (Entity): 
   - Representa la tabla "Proveedores" en SQL Server. Es el objeto que el sistema 
     usa para almacenar informacion real como el nombre del laboratorio o distribuidor.

3. VMProveedores (ViewModels): 
   - Es la version "ligera" de los datos para la interfaz web. Ayuda a que solo se 
     envie la informacion necesaria entre el navegador y el servidor.

4. AutoMapper (Utilidades): 
   - Realiza la conversion automatica entre el VMProveedores y la entidad Proveedore. 
     Esto evita escribir codigo manual para copiar propiedad por propiedad.

5. GenericResponse (Utilidades): 
   - Estandariza la respuesta que recibe el JavaScript en el navegador. Asi, la vista 
     siempre sabe si la operacion fue exitosa o si hubo un error (como un RUC duplicado).
********************************************************************************************
*/