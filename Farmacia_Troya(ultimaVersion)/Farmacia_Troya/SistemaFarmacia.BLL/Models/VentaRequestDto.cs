using System;
using System.Collections.Generic;

namespace SistemaFarmacia.BLL.Models
{
    public class VentaRequestDto
    {
        // ✅ CAMBIADO: De string Cliente a int? IdCliente
        public int? IdCliente { get; set; }  // NULL = Consumidor Final

        public int IdFormPago { get; set; }
        public int IdUsuario { get; set; }
        public decimal TotalVenta { get; set; }
        public List<DetalleVentaRequest> Productos { get; set; } = new List<DetalleVentaRequest>();
    }

    public class DetalleVentaRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public int IdPrecioProducto { get; set; }
    }
}


/*
namespace SistemaFarmacia.BLL.Models
{
    public class VentaRequestDto
    {
        public string? Cliente { get; set; }
        public int IdFormPago { get; set; }
        public int IdUsuario { get; set; }
        public decimal TotalVenta { get; set; }
        public List<DetalleVentaRequest> Productos { get; set; } = new List<DetalleVentaRequest>();
    }

    public class DetalleVentaRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public int IdPrecioProducto { get; set; }
    }

    
}
*/

/*
namespace SistemaFarmacia.BLL.Models
{
    public class VentaRequestDto
    {
        public string? Cliente { get; set; }
        public int IdFormPago { get; set; }
        public int IdUsuario { get; set; }
        public decimal TotalVenta { get; set; }
        // Esta lista simula el "detalle" que viene del front-end
        public List<DetalleVentaRequest> Productos { get; set; } = new List<DetalleVentaRequest>();
    }

    public class DetalleVentaRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public int IdPrecioProducto { get; set; }
    }
}

*/