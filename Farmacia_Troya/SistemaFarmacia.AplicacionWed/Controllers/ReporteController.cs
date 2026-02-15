using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.AplicacionWed.Controllers
{
    public class ReporteController : Controller
    {
        private readonly FarmaciaTroyaContext _context;

        public ReporteController(FarmaciaTroyaContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerReporteVentas(string fechaInicio, string fechaFin)
        {
            try
            {
                // Convertir fechas
                DateTime inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1).AddSeconds(-1);

                // Obtener ventas con sus detalles
                var ventas = await _context.Ventas
                    .Include(v => v.IdUsuarioNavigation)
                    .Include(v => v.Transacciones)
                        .ThenInclude(t => t.IdProductoNavigation)
                    .Where(v => v.FechaHoraVenta >= inicio && v.FechaHoraVenta <= fin)
                    .OrderByDescending(v => v.FechaHoraVenta)
                    .ToListAsync();

                // Formatear datos para la tabla
                var reporte = new List<object>();

                foreach (var venta in ventas)
                {
                    // Extraer documento y nombre del cliente
                    string documentoCliente = ExtraerDocumentoCliente(venta.Cliente ?? "", venta.DocumentoCliente ?? "");
                    string nombreCliente = ExtraerNombreCliente(venta.Cliente ?? "");

                    // Calcular subtotal e IVA (13% incluido)
                    decimal subtotalVenta = venta.TotalVenta ?? 0 / 1.13m;
                    decimal ivaVenta = (venta.TotalVenta ?? 0) - subtotalVenta;

                    foreach (var trans in venta.Transacciones)
                    {
                        // Obtener precio del producto (usar el actual)
                        decimal precioProducto = await _context.PrecioProductos
                            .Where(pp => pp.IdProducto == trans.IdProducto)
                            .OrderByDescending(pp => pp.IdPrecioProducto)
                            .Select(pp => pp.Precio ?? 0)
                            .FirstOrDefaultAsync();

                        int cantidad = Math.Abs(trans.Cantidad ?? 0);
                        decimal totalProducto = cantidad * precioProducto;

                        reporte.Add(new
                        {
                            fechaRegistro = venta.FechaHoraVenta?.ToString("dd/MM/yyyy HH:mm") ?? "N/A",
                            numeroVenta = venta.IdVenta.ToString().PadLeft(5, '0'),
                            tipoDocumento = "Ticket",
                            documentoCliente = documentoCliente,
                            nombreCliente = nombreCliente.ToUpper(),
                            subtotalVenta = subtotalVenta.ToString("N2"),
                            ivaVenta = ivaVenta.ToString("N2"),
                            totalVenta = venta.TotalVenta?.ToString("N2") ?? "0.00",
                            producto = trans.IdProductoNavigation?.NombreProducto ?? "N/A",
                            cantidad = cantidad,
                            precio = precioProducto.ToString("N2"),
                            total = totalProducto.ToString("N2")
                        });
                    }
                }

                return Json(new { data = reporte });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerReporteVentas: {ex.Message}");
                return Json(new { data = new List<object>() });
            }
        }

        // Métodos auxiliares para extraer documento y nombre
        private string ExtraerDocumentoCliente(string cliente, string documentoCliente)
        {
            if (!string.IsNullOrEmpty(documentoCliente))
                return documentoCliente;

            if (string.IsNullOrEmpty(cliente))
                return "N/A";

            if (cliente.Contains("(") && cliente.Contains(")"))
            {
                int inicio = cliente.IndexOf("(") + 1;
                int fin = cliente.IndexOf(")");
                if (inicio < fin)
                {
                    return cliente.Substring(inicio, fin - inicio).Trim();
                }
            }
            return "N/A";
        }

        private string ExtraerNombreCliente(string cliente)
        {
            if (string.IsNullOrEmpty(cliente))
                return "CONSUMIDOR FINAL";

            if (cliente.Contains("(") && cliente.Contains(")"))
            {
                int inicioParentesis = cliente.IndexOf("(");
                return cliente.Substring(0, inicioParentesis).Trim();
            }
            return cliente.Trim();
        }
    }
}





/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO:
Es el encargado de generar el historial de ventas. Su funcion principal es buscar 
en la base de datos todo lo vendido entre dos fechas elegidas por el usuario, 
calcular los impuestos (como el IVA del 13%) y organizar los nombres de los 
clientes para que el dueño de la farmacia pueda ver un informe limpio y ordenado.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. FarmaciaTroyaContext (DAL):
   - Se conecta directamente a la base de datos para extraer la informacion de 
     Ventas, Productos y Precios. Aqui no se usa un servicio intermedio para 
     poder combinar varias tablas en una sola consulta rapida.

2. Entidades (Venta, Transaccione, Producto):
   - El controlador "navega" por estas tablas. De la Venta saca el total, de la 
     Transaccion saca que producto fue y de la tabla Producto saca el nombre.

3. PrecioProducto (Entity):
   - Se usa para buscar el precio que tenia el producto al momento de generar 
     el reporte y mostrar el detalle exacto de la ganancia.

4. Formato JSON:
   - Envía los datos listos para que una tabla en la pagina web (DataTables) 
     los muestre sin necesidad de recargar toda la pagina.

5. Metodos Auxiliares (ExtraerDocumento/Nombre):
   - Son "ayudantes" internos que limpian el texto. Si un cliente esta guardado 
     como "Juan Perez (00123)", estos metodos separan el nombre por un lado 
     y el documento por otro para que el reporte se vea profesional.
********************************************************************************************
*/