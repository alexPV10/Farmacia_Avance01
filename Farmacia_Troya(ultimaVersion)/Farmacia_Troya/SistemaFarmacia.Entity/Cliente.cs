using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFarmacia.Entity
{
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCliente { get; set; }

        [Required]
        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(100)]
        public string? Correo { get; set; }

        [StringLength(20)]
        public string? Dui { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        // Relación con Ventas (un cliente puede tener muchas ventas)
        public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}