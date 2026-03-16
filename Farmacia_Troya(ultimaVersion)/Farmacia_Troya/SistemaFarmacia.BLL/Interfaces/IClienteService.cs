using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IClienteService
    {
        Task<List<Cliente>> Lista();
        Task<Cliente> Crear(Cliente entidad);
        Task<Cliente> Editar(Cliente entidad);
        Task<bool> Eliminar(int idCliente);
        Task<Cliente> ObtenerPorId(int idCliente);
        Task<List<Cliente>> BuscarClientes(string termino);
        // Cliente por defecto
        Task<Cliente> ObtenerConsumidorFinal(); 
    }
}