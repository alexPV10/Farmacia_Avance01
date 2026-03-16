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


/*
********************************************************************************************
Objeto especializado para el transporte de datos de compra hacia la capa de negocio (BLL). 
A diferencia del ViewModel, este solo contiene los datos esenciales necesarios para 
procesar un registro de mercancia, como IDs, precios, lotes y fechas de vencimiento.

CONEXIONES CLAVE:
1. ICompraService: Recibe este objeto para procesar la insercion o edicion.
2. ComprasController: Lo genera mediante AutoMapper a partir de la informacion de la vista.
********************************************************************************************
*/