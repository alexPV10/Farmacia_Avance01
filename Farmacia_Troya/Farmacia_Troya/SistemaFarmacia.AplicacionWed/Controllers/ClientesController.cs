using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.AplicacionWed.Utilidades.Response;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IClienteService _clienteService;

        public ClientesController(IMapper mapper, IClienteService clienteService)
        {
            _mapper = mapper;
            _clienteService = clienteService;
        }

        // busca clientes por un termino (nombre, dui, etc) para el select2
        [HttpGet]
        public async Task<IActionResult> BuscarClientes(string termino)
        {
            try
            {
                // obtiene la lista de clientes que coinciden con el termino
                var lista = await _clienteService.BuscarClientes(termino ?? "");
                // convierte la entidad a viewmodel
                var vmLista = _mapper.Map<List<VMCliente>>(lista);

                // da el formato especial que necesita el select2
                var resultado = vmLista.Select(c => new {
                    id = c.IdCliente,
                    text = c.NombreCompleto,
                    nombre = c.Nombre,
                    dui = c.Dui,
                    telefono = c.Telefono,
                    correo = c.Correo
                });

                return Json(resultado);
            }
            catch (Exception ex)
            {
                // si hay error devuelve lista vacia
                return Json(new List<object>());
            }
        }

        // obtiene el cliente por defecto "consumidor final"
        [HttpGet]
        public async Task<IActionResult> ObtenerConsumidorFinal()
        {
            try
            {
                // busca el cliente especial en la base de datos
                var consumidor = await _clienteService.ObtenerConsumidorFinal();
                var vmConsumidor = _mapper.Map<VMCliente>(consumidor);

                // devuelve los datos en formato select2
                return Json(new
                {
                    id = vmConsumidor.IdCliente,
                    text = vmConsumidor.NombreCompleto,
                    nombre = vmConsumidor.Nombre,
                    dui = vmConsumidor.Dui
                });
            }
            catch (Exception ex)
            {
                // si falla devuelve un objeto por defecto
                return Json(new { id = 0, text = "CONSUMIDOR FINAL" });
            }
        }

        // crea un nuevo cliente
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VMCliente modelo)
        {
            // prepara la respuesta generica
            GenericResponse<VMCliente> gResponse = new GenericResponse<VMCliente>();
            try
            {
                // convierte el viewmodel a entidad
                var entidad = _mapper.Map<Cliente>(modelo);
                // guarda en la base de datos
                var clienteCreado = await _clienteService.Crear(entidad);

                gResponse.Estado = true;
                gResponse.objeto = _mapper.Map<VMCliente>(clienteCreado);
            }
            catch (Exception ex)
            {
                // si hay error devuelve el mensaje
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return Ok(gResponse);
        }
    }
}