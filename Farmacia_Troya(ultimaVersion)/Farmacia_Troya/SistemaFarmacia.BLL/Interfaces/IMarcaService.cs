using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IMarcaService
    {
        Task<List<Marca>> Lista();

        Task<Marca> Crear(Marca entidad);

        Task<Marca> Editar(Marca entidad);

        Task<bool> Eliminar(int idMarca);

    }
}




/*
********************************************************************************************
Establece las reglas obligatorias para el manejo de marcas en la capa de negocio. 
Define que cualquier servicio de marcas debe ser capaz de listar, crear, editar 
y eliminar, garantizando que el controlador siempre tenga estas funciones disponibles.

CONEXIONES CLAVE:
1. MarcaService.cs (BLL): Es la clase que implementa estas funciones con la logica real.
2. MarcasController (Web): Utiliza esta interfaz para pedir operaciones sin conocer 
   los detalles internos de la base de datos.
3. Marca (Entity): Es el objeto principal que fluye a traves de estos metodos.
********************************************************************************************
*/