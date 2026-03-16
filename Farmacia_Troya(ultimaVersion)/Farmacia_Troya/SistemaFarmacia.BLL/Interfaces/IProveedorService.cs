using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IProveedorService
    {
        Task<List<Proveedore>> Lista();

        Task<Proveedore> Crear(Proveedore entidad);

        Task<Proveedore> Editar(Proveedore entidad);

        Task<bool> Eliminar(int idProveedor); 
    }
}



/*
********************************************************************************************
Establece las funciones obligatorias para el manejo de proveedores en la capa de negocio. 
Permite que el controlador ejecute acciones comerciales (comoRegistrar uno nuevo) 
sin preocuparse por las reglas tecnicas de la base de datos.

CONEXIONES CLAVE:
1. ProveedoresController (Web): La utiliza para realizar las peticiones desde la vista.
2. Proveedore (Entity): Es el objeto principal que fluye a traves de estos metodos.
3. ProveedorService (Implementacion): Es la clase que le da vida a estos metodos.
********************************************************************************************
*/