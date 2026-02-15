using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string? NombreProducto { get; set; }

    public string? Descripcion { get; set; }

    public string? Ubicacion { get; set; }

    public int? IdMarca { get; set; }

    public int? IdPresentacion { get; set; }

    public virtual Marca? IdMarcaNavigation { get; set; }

    public virtual Presentacione? IdPresentacionNavigation { get; set; }

    public virtual ICollection<PrecioProducto> PrecioProductos { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
}


/*
********************************************************************************************
Es la base del inventario. Define las caracteristicas fijas de cada articulo, como su 
nombre, donde esta guardado (Ubicacion) y que tipo de medicina es. No guarda el precio 
directamente, sino que se apoya en otras tablas para ser mas flexible.

CONEXIONES CLAVE:
1. Marca y Presentacione: Definen quien lo fabrica y en que formato viene (Pastilla, Jarabe).
2. PrecioProductos: Coleccion que permite tener un historial de precios o costos por proveedor.
3. Transacciones: Conecta con el kardex para calcular cuanto stock queda disponible.
********************************************************************************************
*/