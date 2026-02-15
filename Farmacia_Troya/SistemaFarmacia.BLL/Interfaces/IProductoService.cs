using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Models;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> Buscar(string busqueda);

        Task<List<ProductoListaDto>> Lista();

        Task<Producto> Crear(Producto entidad);

        Task<Producto> Editar(Producto entidad);

        Task<bool> Eliminar(int idProducto);

        Task<bool> PuedeEditar(int idProducto);

        Task<bool> PuedeEliminar(int idProducto);
    }
}



/*
********************************************************************************************
Establece las reglas para gestionar el catalogo de productos. A diferencia de otros 
servicios, este incluye metodos de seguridad (PuedeEditar/PuedeEliminar) para verificar 
si un producto esta siendo usado en ventas antes de alterarlo, y usa DTOs para 
enviar listas de datos mas ligeras y rapidas.

CONEXIONES CLAVE:
1. ProductoListaDto: Se usa en el metodo "Lista" para devolver informacion resumida.
2. Producto (Entity): Se usa para las operaciones de creacion y edicion profunda.
3. ProductoController: Es el cliente principal que consume todas estas funciones.
********************************************************************************************
*/
