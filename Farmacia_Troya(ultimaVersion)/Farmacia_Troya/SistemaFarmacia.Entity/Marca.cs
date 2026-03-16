using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Marca
{
    public int IdMarca { get; set; }

    public string? NombreMarca { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}


/*
********************************************************************************************
Representa la tabla "marcas" de SQL Server. Es el modelo de datos real que almacena el 
nombre de los laboratorios o fabricantes. Es la pieza fundamental que permite agrupar 
los productos por su origen comercial.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. FarmaciaTroyaContext (DAL): 
   - Es utilizada por el DbContext para crear el set de datos (DbSet<Marca>) que permite 
     hacer consultas LINQ a la base de datos.

2. Producto (Entity): 
   - Tiene una relacion de uno a muchos (ICollection<Producto>). Esto permite que, 
     desde una marca, puedas saber que lista de productos pertenecen a ella.

3. IMarcaService (BLL): 
   - Es el objeto que el servicio manipula directamente para realizar las operaciones 
     de guardado, edicion y lectura antes de enviarlos al controlador.

4. AutoMapper: 
   - Es el punto de origen para transformar estos datos crudos en un "VMMarca" 
     que sea seguro de mostrar en la web.
********************************************************************************************
*/