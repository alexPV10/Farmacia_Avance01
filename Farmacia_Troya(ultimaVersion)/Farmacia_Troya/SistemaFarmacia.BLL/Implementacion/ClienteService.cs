using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class ClienteService : IClienteService
    {
        // repositorio generico para operaciones basicas
        private readonly IGenericRepository<Cliente> _clienteRepository;
        // repositorio especifico para consultas personalizadas de clientes
        private readonly IClienteRepository _clienteRepositoryEspecifico;

        public ClienteService(
            IGenericRepository<Cliente> clienteRepository,
            IClienteRepository clienteRepositoryEspecifico)
        {
            _clienteRepository = clienteRepository;
            _clienteRepositoryEspecifico = clienteRepositoryEspecifico;
        }

        // devuelve todos los clientes ordenados por nombre
        public async Task<List<Cliente>> Lista()
        {
            IQueryable<Cliente> query = await _clienteRepository.Consultar();
            return await query.OrderBy(c => c.Nombre).ToListAsync();
        }

        // crea un nuevo cliente validando que el dui no exista
        public async Task<Cliente> Crear(Cliente entidad)
        {
            try
            {
                // valida que no exista un cliente con el mismo dui
                if (!string.IsNullOrEmpty(entidad.Dui))
                {
                    var existente = await _clienteRepositoryEspecifico.ObtenerPorDui(entidad.Dui);
                    if (existente != null)
                        throw new Exception($"Ya existe un cliente con el DUI {entidad.Dui}");
                }

                Cliente clienteCreado = await _clienteRepository.Crear(entidad);
                return clienteCreado;
            }
            catch
            {
                throw;
            }
        }

        // edita un cliente existente
        public async Task<Cliente> Editar(Cliente entidad)
        {
            try
            {
                // busca el cliente por su id
                Cliente clienteEncontrado = await _clienteRepository.Obtener(c => c.IdCliente == entidad.IdCliente);

                // actualiza los campos basicos
                clienteEncontrado.Nombre = entidad.Nombre;
                clienteEncontrado.Correo = entidad.Correo;
                clienteEncontrado.Telefono = entidad.Telefono;

                // si viene un dui diferente al actual, valida que no exista en otro cliente
                if (!string.IsNullOrEmpty(entidad.Dui) && entidad.Dui != clienteEncontrado.Dui)
                {
                    var existente = await _clienteRepositoryEspecifico.ObtenerPorDui(entidad.Dui);
                    if (existente != null && existente.IdCliente != entidad.IdCliente)
                        throw new Exception($"Ya existe otro cliente con el DUI {entidad.Dui}");

                    clienteEncontrado.Dui = entidad.Dui;
                }

                bool respuesta = await _clienteRepository.Editar(clienteEncontrado);

                if (!respuesta)
                    throw new Exception("No se pudo editar el cliente");

                return clienteEncontrado;
            }
            catch
            {
                throw;
            }
        }

        // elimina un cliente si no tiene ventas asociadas
        public async Task<bool> Eliminar(int idCliente)
        {
            try
            {
                // busca el cliente por su id
                Cliente clienteEncontrado = await _clienteRepository.Obtener(c => c.IdCliente == idCliente);

                // verifica si tiene ventas antes de eliminar
                if (clienteEncontrado.Ventas != null && clienteEncontrado.Ventas.Any())
                    throw new Exception("No se puede eliminar el cliente porque tiene ventas registradas");

                return await _clienteRepository.Eliminar(clienteEncontrado);
            }
            catch
            {
                throw;
            }
        }

        // obtiene un cliente por su id
        public async Task<Cliente> ObtenerPorId(int idCliente)
        {
            return await _clienteRepository.Obtener(c => c.IdCliente == idCliente);
        }

        // busca clientes por nombre o dui usando el termino de busqueda
        public async Task<List<Cliente>> BuscarClientes(string termino)
        {
            return await _clienteRepositoryEspecifico.BuscarClientes(termino);
        }

        // obtiene o crea el cliente por defecto "consumidor final"
        public async Task<Cliente> ObtenerConsumidorFinal()
        {
            // busca si ya existe el consumidor final
            var consumidor = await _clienteRepository.Obtener(c => c.Nombre == "CONSUMIDOR FINAL");

            if (consumidor == null)
            {
                // si no existe, lo crea
                consumidor = new Cliente
                {
                    Nombre = "CONSUMIDOR FINAL",
                    Dui = "CF"
                };
                consumidor = await _clienteRepository.Crear(consumidor);
            }

            return consumidor;
        }
    }
}