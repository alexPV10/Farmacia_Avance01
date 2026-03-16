using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Proveedore
{
    public int IdProveedor { get; set; }

    public string? NombreProveedor { get; set; }

    public string? TelefonoProveedor { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual ICollection<PrecioProducto> PrecioProductos { get; set; } = new List<PrecioProducto>();
}


/*
********************************************************************************************
Representa la tabla de proveedores en la base de datos. Almacena la identidad y el 
contacto de quienes surten la farmacia. Es una pieza clave para la trazabilidad de 
las compras y el control de costos de los productos.

CONEXIONES CLAVE:
1. Compras: Relacion que permite ver todo el historial de pedidos hechos a este proveedor.
2. PrecioProductos: Vincula al proveedor con los precios de costo de cada producto, 
   permitiendo saber quien ofrece el mejor precio.
********************************************************************************************
*/