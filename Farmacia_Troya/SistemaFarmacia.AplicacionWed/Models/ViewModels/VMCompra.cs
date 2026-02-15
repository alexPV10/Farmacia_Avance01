namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMCompra
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public int IdProveedor { get; set; }
        public string? NombreProveedor { get; set; }
        public int? CantidadProductosCompra { get; set; }
        public decimal? TotalCompra { get; set; } // Aquí se guardarán los 18.00
        public decimal Precio { get; set; }      // Aquí se guardará el precio de venta
        public string? LoteProveedor { get; set; }
        public string? LoteInterno { get; set; }
        public string? FechaVencimiento { get; set; }
        public string? FechaHoraCompra { get; set; }
    }
}



/*
********************************************************************************************
Modelo de vista diseñado para la interfaz de compras. Adapta los datos complejos de la 
base de datos (como fechas y IDs) a formatos de texto simples para mostrar en tablas 
y capturar informacion desde el formulario de entrada de productos.

CONEXIONES CLAVE:
1. Compras/Index.cshtml: Se vincula con los campos del formulario y la tabla de historial.
2. ComprasController: Recibe este objeto desde la vista para iniciar el proceso de guardado.
3. AutoMapper: Se utiliza para transformar este modelo hacia el DTO de logica de negocio.
********************************************************************************************
*/



