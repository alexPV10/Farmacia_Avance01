using System;

namespace SistemaFarmacia.BLL.Models
{
    public class CompraListaDto
    {
        public int IdCompra { get; set; }
        public decimal? TotalCompra { get; set; }
        public int? CantidadProductosCompra { get; set; }

        // CORRECCIÓN: Deben ser string para que acepten "LI" o "LP"
        public string? LoteInterno { get; set; }
        public string? LoteProveedor { get; set; }

        public DateTime? FechaHoraCompra { get; set; }
        public DateTime? fechaVencimiento { get; set; }
        public int IdProveedor { get; set; }
        public string? NombreProveedor { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string? NombreMarca { get; set; }
        public string? TipoPresentacion { get; set; }
        public decimal Precio { get; set; }
        public int IdPrecioProducto { get; set; }
    }
}
// Este DTO sirve para mostrar la información detallada en la tabla de la interfaz de usuario.