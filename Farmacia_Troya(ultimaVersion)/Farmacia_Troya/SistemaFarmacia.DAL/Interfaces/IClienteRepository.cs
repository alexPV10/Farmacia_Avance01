using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SistemaFarmacia.DAL.Interfaces
{
    // interfaz especifica para clientes, hereda del generico
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        // busca un cliente por su numero de dui exacto
        Task<Cliente> ObtenerPorDui(string dui);

        // busca un cliente por su numero de telefono exacto
        Task<Cliente> ObtenerPorTelefono(string telefono);

        /* busca clientes por nombre, telefono o dui usando un termino de busqueda parcial
           se usa para el autocompletado del select2 */
        Task<List<Cliente>> BuscarClientes(string termino);
    }
}