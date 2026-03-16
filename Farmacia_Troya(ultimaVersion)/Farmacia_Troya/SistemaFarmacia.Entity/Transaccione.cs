using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Transaccione
{
    public int IdTransaccion { get; set; }

    public string? TipoTransaccion { get; set; }
    //en el caso de Catidad hace referencia al stock de un producto 
    public int? Cantidad { get; set; }

    public DateTime? FechaHoraTransaccion { get; set; }

    public int? IdProducto { get; set; }

    public int? IdCompra { get; set; }

    public int? IdVenta { get; set; }

    public int? IdDevolucion { get; set; }

    public virtual Compra? IdCompraNavigation { get; set; }

    public virtual Devolucione? IdDevolucionNavigation { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}



/*
********************************************************************************************
Es el historial de movimientos de inventario (Kardex). Cada vez que hay una compra, 
venta o devolucion, se registra aqui. La propiedad "Cantidad" es vital, ya que permite 
calcular el stock actual sumando y restando estos registros.

CONEXIONES CLAVE:
1. Producto: Identifica a que medicina pertenece el movimiento.
2. Compra / Venta / Devolucion: Identifica el origen del movimiento para trazabilidad.
3. DashBoardController: Usado para calcular el "Top 5" de productos mas vendidos.
********************************************************************************************
*/