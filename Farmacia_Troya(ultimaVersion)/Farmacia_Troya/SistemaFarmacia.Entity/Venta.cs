using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFarmacia.Entity
{
    public partial class Venta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVenta { get; set; }
        public int? CantidadProductosVenta { get; set; }
        public decimal? TotalVenta { get; set; }
        public DateTime? FechaHoraVenta { get; set; }
        public int? IdUsuario { get; set; }
        public int? IdFormPago { get; set; }
        public int? IdPrecioProducto { get; set; }
        // NUEVA PROPIEDAD:
        public int? IdCliente { get; set; }
        // NUEVA RELACIÓN:
        public virtual Cliente? IdClienteNavigation { get; set; }
        public virtual Formaspago? IdFormPagoNavigation { get; set; }
        public virtual PrecioProducto? IdPrecioProductoNavigation { get; set; }
        public virtual Usuario? IdUsuarioNavigation { get; set; }
        public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();
        public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();



    }
}



/*
********************************************************************************************
Representa el registro de una venta realizada en la farmacia. Incluye la informacion 
del cliente (Nombre y Documento), el total pagado y los vinculos con el usuario que 
atendio, la forma de pago y los productos vendidos.

CONEXIONES CLAVE:
1. Tabla Ventas: Mapea directamente con los registros historicos de ingresos.
2. Transacciones: Se conecta con esta tabla para registrar la salida de stock.
3. Formaspago / Usuario: Relaciones para saber quien vendio y como se cobro.
********************************************************************************************
*/