using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.DAL.Implementacion
{
    // repositorio especifico para clientes, hereda del generico
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        // contexto de base de datos para consultas personalizadas
        private readonly FarmaciaTroyaContext _dbContext;

        public ClienteRepository(FarmaciaTroyaContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        // busca un cliente por su numero de dui exacto
        public async Task<Cliente> ObtenerPorDui(string dui)
        {
            return await _dbContext.Clientes
                .FirstOrDefaultAsync(c => c.Dui == dui);
        }

        // busca un cliente por su numero de telefono exacto
        public async Task<Cliente> ObtenerPorTelefono(string telefono)
        {
            return await _dbContext.Clientes
                .FirstOrDefaultAsync(c => c.Telefono == telefono);
        }

        // busca clientes por nombre, telefono o dui que coincidan con el termino
        // devuelve maximo 10 resultados para no sobrecargar el select2
        public async Task<List<Cliente>> BuscarClientes(string termino)
        {
            // si el termino esta vacio devuelve lista vacia
            if (string.IsNullOrWhiteSpace(termino))
                return new List<Cliente>();

            termino = termino.ToLower().Trim();

            return await _dbContext.Clientes
                .Where(c =>
                    c.Nombre.ToLower().Contains(termino) ||
                    (c.Telefono != null && c.Telefono.Contains(termino)) ||
                    (c.Dui != null && c.Dui.Contains(termino))
                )
                .OrderBy(c => c.Nombre)
                .Take(10) // limita a 10 resultados
                .ToListAsync();
        }
    }
}