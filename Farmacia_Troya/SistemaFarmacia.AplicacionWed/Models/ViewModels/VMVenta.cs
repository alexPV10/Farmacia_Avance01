namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VentaVM
    {
        public string DocumentoCliente { get; set; }
        public string NombreCliente { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaVM> DetalleVenta { get; set; }
    }

    public class DetalleVentaVM
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }
    }
}

/*
 namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMVenta
    {
        public int IdVenta { get; set; }

        public string? Cliente { get; set; }

        public DateTime? FechaHoraVenta { get; set; }

        public decimal? TotalVenta  { get; set; }   

        public int? CantidadProductosVenta { get; set; }

        public int? IdUsuario { get; set; }

        public int? IdFormaPago { get; set; }

        public int? IdPrecioProdcuto { get; set; }

    }
}
*/