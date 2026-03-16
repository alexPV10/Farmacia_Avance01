using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Presentacione
{
    public int IdPresentacion { get; set; }

    public string? TipoPresentacion { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}



/*
********************************************************************************************
Es el reflejo directo de la tabla "presentaciones" en la base de datos. Almacena el ID 
y el nombre del formato (Jarabe, Pastilla, etc.). Es la base sobre la cual se 
construye todo el inventario de medicamentos.

CONEXIONES CLAVE:
1. Producto (Entity): Tiene una relacion de uno a muchos; una presentacion puede 
   estar en muchos productos diferentes.
2. FarmaciaTroyaContext: Es mapeada por el contexto para permitir consultas SQL.
********************************************************************************************
*/