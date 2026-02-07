using System;

namespace SistemaFarmacia.BLL.Models
{
    public class CompraRequestDto
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }
        public decimal Precio { get; set; } // Total de la compra
        public decimal PrecioVenta { get; set; } // Precio unitario para PrecioProducto
        public int? CantidadProductosCompra { get; set; }
        public string LoteInterno { get; set; }
        public string LoteProveedor { get; set; }
        public DateTime? fechaVencimiento { get; set; }
    }
}