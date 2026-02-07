using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFarmacia.Entity;

public partial class Venta
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdVenta { get; set; }
    public string? Cliente { get; set; }
    public int? CantidadProductosVenta { get; set; }
    public decimal? TotalVenta { get; set; }
    public DateTime? FechaHoraVenta { get; set; }
    public int? IdUsuario { get; set; }
    public int? IdFormPago { get; set; }
    public int? IdPrecioProducto { get; set; }

    // Propiedad extendida para recibir la lista de productos desde el JS
    [NotMapped]
    public virtual List<Transaccione> DetalleVenta { get; set; } = new List<Transaccione>();

    public virtual Formaspago? IdFormPagoNavigation { get; set; }
    public virtual PrecioProducto? IdPrecioProductoNavigation { get; set; }
    public virtual Usuario? IdUsuarioNavigation { get; set; }
    public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();
    public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
}

/*
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFarmacia.Entity;

public partial class Venta
{
    public int IdVenta { get; set; }
    public string? Cliente { get; set; }
    public int? CantidadProductosVenta { get; set; }
    public decimal? TotalVenta { get; set; }
    public DateTime? FechaHoraVenta { get; set; }
    public int? IdUsuario { get; set; }
    public int? IdFormPago { get; set; }
    public int? IdPrecioProducto { get; set; } // Esta debe coincidir con la FK

    public virtual Formaspago? IdFormPagoNavigation { get; set; }
    public virtual PrecioProducto? IdPrecioProductoNavigation { get; set; }
    public virtual Usuario? IdUsuarioNavigation { get; set; }
    public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();
    public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
}
*/