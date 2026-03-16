using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Librería para [Key]
using System.ComponentModel.DataAnnotations.Schema; // Librería para [DatabaseGenerated]

namespace SistemaFarmacia.Entity
{
    public partial class Compra
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCompra { get; set; }

        public DateTime? FechaHoraCompra { get; set; }
        public decimal? TotalCompra { get; set; }
        public int? CantidadProductosCompra { get; set; }
        public int IdProveedor { get; set; }
        public string? LoteInterno { get; set; }
        public string? LoteProveedor { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        [NotMapped]
        public int IdProducto { get; set; }

        public virtual Proveedore? IdProveedorNavigation { get; set; }
        public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();
        public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
    }
}

/*using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFarmacia.Entity
{
    public partial class Compra
    {
        public int IdCompra { get; set; }
        public DateTime? FechaHoraCompra { get; set; }
        public decimal? TotalCompra { get; set; }
        public int? CantidadProductosCompra { get; set; }
        public int IdProveedor { get; set; }
        public string? LoteInterno { get; set; }
        public string? LoteProveedor { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        [NotMapped]
        public int IdProducto { get; set; }

        public virtual Proveedore? IdProveedorNavigation { get; set; }
        public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();
        public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
    }
}
*/

/* COMENTARIO: Esta es la clase que representa la tabla 'compras' en SQL Server. 
   Se definieron los lotes como string para admitir caracteres alfanuméricos. */