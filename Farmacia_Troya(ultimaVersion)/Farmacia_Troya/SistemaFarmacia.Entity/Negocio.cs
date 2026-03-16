// SistemaFarmacia.Entity/Negocio.cs
using System;

namespace SistemaFarmacia.Entity
{
    // entidad que representa la tabla negocio en la base de datos
    public class Negocio
    {
        public int IdNegocio { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string Nit { get; set; }
        public string Nrc { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Giro { get; set; }
        public decimal Impuesto { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        // nombre del usuario que realizo la ultima actualizacion
        public string ActualizadoPor { get; set; }
    }
}