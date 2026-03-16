using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class PrecioProducto
{
    public int IdPrecioProducto { get; set; }
    //Precio se refiere al Precio de venta al publico este Campo se debe visualizar en Productos
    public decimal? Precio { get; set; }

    public int? IdProducto { get; set; }

    public int? IdProveedor { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Proveedore? IdProveedorNavigation { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();

    //relationship with purchases
    //public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();
}



/*
********************************************************************************************
Representa la tabla que almacena los precios de venta al publico. Lo mas importante 
es que vincula un producto con un proveedor, permitiendo saber a quien se le 
compro y a que precio se debe vender.

CONEXIONES CLAVE:
1. Producto (IdProductoNavigation): Relacion para saber a que medicina pertenece el precio.
2. Proveedore (IdProveedorNavigation): Identifica que proveedor surte el producto a ese costo.
3. Venta: Se conecta con las ventas para registrar el precio exacto al que se dio el articulo.
********************************************************************************************
*/