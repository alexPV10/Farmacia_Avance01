using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface ICompraService
    {
        Task<List<CompraListaDto>> Lista();
        Task<Compra> Crear(CompraRequestDto entidad);
        Task<Compra> Editar(CompraRequestDto entidad); // Actualizado a CompraRequestDto

        Task<bool> Eliminar(int id); // Cambiado a 'id'
    }
}

/*using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface ICompraService
    {
        Task<List<CompraListaDto>> Lista();

        Task<Compra> Crear(CompraRequestDto entidad); //se cambio de Compra a CompraRequestDto

        Task<Compra> Editar(Compra entidad);

        //Task<bool> Eliminar(int idCompra);

    }
}
*/

/* Interfaz de Servicio de Compras:
   Define el contrato de operaciones de negocio para el módulo de compras. 
   Establece los métodos necesarios para listar registros (usando DTOs), 
   registrar nuevas compras (mediante objetos de solicitud especializados) 
   y actualizar la información existente en el sistema.
*/