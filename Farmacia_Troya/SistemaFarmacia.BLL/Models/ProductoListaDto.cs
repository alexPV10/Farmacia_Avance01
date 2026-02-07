/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Models
{
    public class ProductoListaDto
    {
        public int IdProducto { get; set; }

        public string? NombreProducto { get; set; }

        public string? Descripcion { get; set; }

        public string? Ubicacion { get; set; }

        public int? IdMarca { get; set; }
        public string? NombreMarca { get; set; }

        public int? IdPresentacion { get; set; }
        public string? NombrePresentacion { get; set; }

        //Campos solo para visualizacion
        //Cantidad traida de la tabla Transacciones, Cantidad revela el stcok de un producto
        public int? Cantidad { get; set; }

        //Precio traido de la tabla precioProducto por que cada producto tiene un precio diferente aunque sean de igaules marcas o direntes presentacion 
        public decimal? Precio { get; set; }
        //fechavencimiento traido de la tabla compra para darle un seguimento al producto
        public DateTime? FechaVencimiento { get; set; }
        //LoterInterno traido de la tabla compra  
        public int? LoteInterno { get; set; }

        public bool PuedeEditar{  get; set; }

        public bool PuedeEliminar { get; set; }
    }
}
*/

using System;

namespace SistemaFarmacia.BLL.Models
{
    public class ProductoListaDto
    {
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string? Descripcion { get; set; }
        public string? Ubicacion { get; set; }
        public int? IdMarca { get; set; }
        public string? NombreMarca { get; set; }
        public int? IdPresentacion { get; set; }
        public string? NombrePresentacion { get; set; }
        public int? Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        // CORREGIDO: string para mostrar el lote en la tabla de productos
        public string? LoteInterno { get; set; }

        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
    }
}


/* DTO de Visualización de Productos: 
   Optimiza el listado en la interfaz al consolidar datos de múltiples tablas 
   (Marcas, Presentaciones, Compras y Precios). Proporciona información clave 
   como stock, lote y vencimiento, junto con reglas de negocio para habilitar 
   o deshabilitar acciones de edición y eliminación en el frontend.
*/