namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMCompra
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public int IdProveedor { get; set; }
        public string? NombreProveedor { get; set; }
        public int CantidadProductosCompra { get; set; }

        // Este campo recibe el Total de la factura ($18.00)
        public decimal Precio { get; set; }
        // Este campo recibe el Precio de Venta Unitario ($0.18)
        public decimal PrecioVenta { get; set; }

        public string? LoteProveedor { get; set; }
        public string? LoteInterno { get; set; }
        public string? FechaVencimiento { get; set; }
        public string? FechaHoraCompra { get; set; }
        public string? NombreMarca { get; set; }
        public string? TipoPresentacion { get; set; }
        public decimal TotalCompra { get; set; } // Para mostrar en la tabla
    }
}

/*using System;

namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMCompra
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public int IdProveedor { get; set; }
        public string? NombreProveedor { get; set; }

        // Propiedad corregida para el AutoMapper
        public int CantidadProductosCompra { get; set; }

        public decimal Precio { get; set; }
        public decimal PrecioVenta { get; set; }
        public string? LoteProveedor { get; set; }
        public string? LoteInterno { get; set; }
        public string? FechaHoraCompra { get; set; }
        public string? FechaVencimiento { get; set; }
        public string? NombreMarca { get; set; }
        public string? TipoPresentacion { get; set; }
    }
}
*/

/*namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMCompra
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }
        public int Cantidad { get; set; } // El JS envía cantidadProductosCompra, lo corregiremos en el Profile
        public decimal Precio { get; set; }
        public decimal PrecioVenta { get; set; }
        public string LoteProveedor { get; set; }
        public string LoteInterno { get; set; }
        public string FechaHoraCompra { get; set; }
        public string FechaVencimiento { get; set; }

        // Propiedades para la tabla (DataTable)
        public string NombreProducto { get; set; }
        public string NombreProveedor { get; set; }
    }
}*/