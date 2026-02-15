using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;
using Microsoft.EntityFrameworkCore;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IGenericRepository<PrecioProducto> _precioProductoRepository;

        public VentaService(
            IVentaRepository ventaRepository,
            IGenericRepository<PrecioProducto> precioProductoRepository)
        {
            _ventaRepository = ventaRepository;
            _precioProductoRepository = precioProductoRepository;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== VENTA SERVICE: REGISTRO CORREGIDO ===");
                Console.WriteLine($"Cliente recibido del frontend: {modelo.Cliente}");

                // Validaciones
                if (modelo.Productos == null || modelo.Productos.Count == 0)
                    throw new Exception("La venta debe contener al menos un producto");

                // Obtener documento y nombre separados
                string nombreCliente, documentoCliente;
                ExtraerClienteYSeparar(modelo.Cliente ?? "CONSUMIDOR FINAL", out nombreCliente, out documentoCliente);

                Console.WriteLine($"✅ Nombre extraído: {nombreCliente}");
                Console.WriteLine($"✅ Documento extraído: {documentoCliente ?? "(null)"}");

                // OBTENER EL IdPrecioProducto REAL para cada producto
                var productosConPrecio = new List<(int IdProducto, int Cantidad, decimal Precio, int IdPrecioProducto)>();

                foreach (var producto in modelo.Productos)
                {
                    // Obtener el IdPrecioProducto ACTUAL desde la base de datos
                    var idPrecioProductoReal = await ObtenerIdPrecioProductoActual(producto.IdProducto);

                    if (!idPrecioProductoReal.HasValue)
                    {
                        throw new Exception($"No se encontró precio para el producto ID: {producto.IdProducto}");
                    }

                    productosConPrecio.Add((producto.IdProducto, producto.Cantidad, producto.Precio, idPrecioProductoReal.Value));

                    Console.WriteLine($"Producto: ID={producto.IdProducto}, Cantidad={producto.Cantidad}, Precio={producto.Precio}, IdPrecioProductoReal={idPrecioProductoReal.Value}");
                }

                // AGRUPAR productos por IdPrecioProducto REAL (no el que viene del frontend)
                var productosAgrupados = productosConPrecio
                    .GroupBy(p => p.IdPrecioProducto)
                    .ToList();

                Console.WriteLine($"Se crearán {productosAgrupados.Count} venta(s) por diferentes precios");

                Venta primeraVenta = null;

                // Crear UNA VENTA POR CADA GRUPO DE PRECIO DIFERENTE
                foreach (var grupo in productosAgrupados)
                {
                    var idPrecioProducto = grupo.Key;
                    var productosGrupo = grupo.ToList();

                    // Calcular totales para este grupo
                    int cantidadTotalGrupo = productosGrupo.Sum(p => p.Cantidad);
                    decimal totalGrupo = productosGrupo.Sum(p => p.Precio * p.Cantidad);

                    Console.WriteLine($"Creando venta: IdPrecioProducto={idPrecioProducto}, Cantidad={cantidadTotalGrupo}, Total={totalGrupo}");

                    // Crear entidad Venta para este grupo
                    var venta = new Venta
                    {
                        Cliente = nombreCliente, // Solo el nombre (sin documento)
                        DocumentoCliente = documentoCliente, // Documento en columna separada
                        IdFormPago = modelo.IdFormPago,
                        IdUsuario = modelo.IdUsuario,
                        TotalVenta = totalGrupo,
                        FechaHoraVenta = DateTime.Now,
                        CantidadProductosVenta = cantidadTotalGrupo,
                        IdPrecioProducto = idPrecioProducto // El REAL de la BD
                    };

                    Console.WriteLine($"Venta a guardar: Cliente='{venta.Cliente}', DocumentoCliente='{venta.DocumentoCliente}'");

                    // Crear Transacciones para los productos de este grupo
                    var transacciones = new List<Transaccione>();
                    foreach (var producto in productosGrupo)
                    {
                        var transaccion = new Transaccione
                        {
                            IdProducto = producto.IdProducto,
                            Cantidad = -producto.Cantidad, // ¡NEGATIVO!
                            TipoTransaccion = "Ventas",
                            FechaHoraTransaccion = DateTime.Now
                        };
                        transacciones.Add(transaccion);
                    }

                    venta.Transacciones = transacciones;

                    // Registrar esta venta
                    var ventaRegistrada = await _ventaRepository.Registrar(venta);

                    // Guardar la primera venta para retornar
                    if (primeraVenta == null)
                        primeraVenta = ventaRegistrada;

                    Console.WriteLine($"✅ Venta registrada: ID={ventaRegistrada.IdVenta}");
                    Console.WriteLine($"   Cliente guardado: {ventaRegistrada.Cliente}");
                    Console.WriteLine($"   Documento guardado: {ventaRegistrada.DocumentoCliente}");
                }

                return primeraVenta;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR en VentaService.Registrar: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                throw new Exception($"Error al registrar venta: {ex.Message}", ex);
            }
        }


        // Método auxiliar para separar nombre y documento
        private void ExtraerClienteYSeparar(string clienteCompleto, out string nombre, out string documento)
        {
            if (clienteCompleto.Contains("(") && clienteCompleto.Contains(")"))
            {
                int inicio = clienteCompleto.IndexOf("(");
                int fin = clienteCompleto.IndexOf(")");

                nombre = clienteCompleto.Substring(0, inicio).Trim();
                documento = clienteCompleto.Substring(inicio + 1, fin - inicio - 1).Trim();
            }
            else
            {
                nombre = clienteCompleto;
                documento = null;
            }
        }

        // Método para obtener el IdPrecioProducto ACTUAL de un producto
        private async Task<int?> ObtenerIdPrecioProductoActual(int idProducto)
        {
            try
            {
                var query = await _precioProductoRepository.Consultar();
                var precioProducto = await query
                    .Where(pp => pp.IdProducto == idProducto)
                    .OrderByDescending(pp => pp.IdPrecioProducto)
                    .FirstOrDefaultAsync();

                if (precioProducto == null)
                {
                    Console.WriteLine($"⚠️ No se encontró precio para producto ID: {idProducto}");
                    return null;
                }

                Console.WriteLine($"✓ Precio encontrado: Producto={idProducto}, IdPrecioProducto={precioProducto.IdPrecioProducto}, Precio={precioProducto.Precio}");
                return precioProducto.IdPrecioProducto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error obteniendo precio para producto {idProducto}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            try
            {
                var inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", null);
                var fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", null);
                return await _ventaRepository.Reporte(inicio, fin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en Historial: {ex.Message}");
                throw new Exception($"Error al obtener historial: {ex.Message}", ex);
            }
        }
    }
}

/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;
using Microsoft.EntityFrameworkCore;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IGenericRepository<PrecioProducto> _precioProductoRepository;

        public VentaService(
            IVentaRepository ventaRepository,
            IGenericRepository<PrecioProducto> precioProductoRepository)
        {
            _ventaRepository = ventaRepository;
            _precioProductoRepository = precioProductoRepository;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== VENTA SERVICE: INICIANDO REGISTRO ===");
                Console.WriteLine($"Cliente: {modelo.Cliente}");
                Console.WriteLine($"IdFormPago: {modelo.IdFormPago}");
                Console.WriteLine($"IdUsuario: {modelo.IdUsuario}");
                Console.WriteLine($"TotalVenta: {modelo.TotalVenta}");
                Console.WriteLine($"Productos: {modelo.Productos?.Count ?? 0}");

                // Validaciones básicas
                if (modelo.Productos == null || modelo.Productos.Count == 0)
                    throw new Exception("La venta debe contener al menos un producto");

                // Calcular cantidad total de productos
                int cantidadTotal = modelo.Productos.Sum(p => p.Cantidad);

                // Obtener el IdPrecioProducto del primer producto
                int? idPrecioProducto = null;
                if (modelo.Productos.Any())
                {
                    var primerProducto = modelo.Productos.First();
                    idPrecioProducto = await ObtenerIdPrecioProductoActual(primerProducto.IdProducto);
                    Console.WriteLine($"IdPrecioProducto obtenido: {idPrecioProducto}");
                }

                // 1. Crear entidad Venta a partir del DTO
                var venta = new Venta
                {
                    Cliente = modelo.Cliente ?? "CONSUMIDOR FINAL",
                    IdFormPago = modelo.IdFormPago,
                    IdUsuario = modelo.IdUsuario,
                    TotalVenta = modelo.TotalVenta,
                    FechaHoraVenta = DateTime.Now,
                    CantidadProductosVenta = cantidadTotal, // ¡IMPORTANTE!
                    IdPrecioProducto = idPrecioProducto // ¡IMPORTANTE!
                };

                // 2. Crear Transacciones para cada producto
                var transacciones = new List<Transaccione>();

                foreach (var productoDto in modelo.Productos)
                {
                    Console.WriteLine($"DEBUG Producto DTO: Id={productoDto.IdProducto}, Cantidad={productoDto.Cantidad}");

                    // ¡IMPORTANTE: "Ventas" con S!
                    var transaccion = new Transaccione
                    {
                        IdProducto = productoDto.IdProducto,
                        Cantidad = productoDto.Cantidad,
                        TipoTransaccion = "Ventas", // ¡CORREGIDO: CON 'S'!
                        FechaHoraTransaccion = DateTime.Now
                    };

                    Console.WriteLine($"DEBUG Transacción creada: TipoTransaccion='{transaccion.TipoTransaccion}'");

                    transacciones.Add(transaccion);
                }

                // Asignar transacciones a la venta
                venta.Transacciones = transacciones;

                Console.WriteLine($"Venta creada con {venta.Transacciones.Count} transacciones, cantidad total: {cantidadTotal}, IdPrecioProducto: {idPrecioProducto}");

                // 3. Llamar al repositorio
                var ventaRegistrada = await _ventaRepository.Registrar(venta);

                Console.WriteLine($"Venta registrada exitosamente. ID: {ventaRegistrada.IdVenta}");
                return ventaRegistrada;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR en VentaService.Registrar: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Error interno en el servicio: {ex.Message}", ex);
            }
        }

        // Método para obtener el IdPrecioProducto actual de un producto
        private async Task<int?> ObtenerIdPrecioProductoActual(int idProducto)
        {
            try
            {
                var query = await _precioProductoRepository.Consultar();
                var precioProducto = await query
                    .Where(pp => pp.IdProducto == idProducto)
                    .OrderByDescending(pp => pp.IdPrecioProducto) // El más reciente
                    .FirstOrDefaultAsync();

                return precioProducto?.IdPrecioProducto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error obteniendo IdPrecioProducto para producto {idProducto}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            try
            {
                var inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", null);
                var fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", null);
                return await _ventaRepository.Reporte(inicio, fin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener historial: {ex.Message}", ex);
            }
        }
    }
}
*/

/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;

        public VentaService(IVentaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== VENTA SERVICE: INICIANDO REGISTRO ===");
                Console.WriteLine($"Cliente: {modelo.Cliente}");
                Console.WriteLine($"IdFormPago: {modelo.IdFormPago}");
                Console.WriteLine($"IdUsuario: {modelo.IdUsuario}");
                Console.WriteLine($"TotalVenta: {modelo.TotalVenta}");
                Console.WriteLine($"Productos: {modelo.Productos?.Count ?? 0}");

                // Validaciones básicas
                if (modelo.Productos == null || modelo.Productos.Count == 0)
                    throw new Exception("La venta debe contener al menos un producto");

                // Calcular cantidad total de productos
                int cantidadTotal = modelo.Productos.Sum(p => p.Cantidad);

                // 1. Crear entidad Venta a partir del DTO
                var venta = new Venta
                {
                    Cliente = modelo.Cliente ?? "CONSUMIDOR FINAL",
                    IdFormPago = modelo.IdFormPago,
                    IdUsuario = modelo.IdUsuario,
                    TotalVenta = modelo.TotalVenta,
                    FechaHoraVenta = DateTime.Now,
                    CantidadProductosVenta = cantidadTotal // ¡IMPORTANTE!
                };

                // 2. Crear Transacciones para cada producto
                var transacciones = new List<Transaccione>();

                foreach (var productoDto in modelo.Productos)
                {
                    Console.WriteLine($"DEBUG Producto DTO: Id={productoDto.IdProducto}, Cantidad={productoDto.Cantidad}");

                    // ¡IMPORTANTE: "Ventas" con S!
                    var transaccion = new Transaccione
                    {
                        IdProducto = productoDto.IdProducto,
                        Cantidad = productoDto.Cantidad,
                        TipoTransaccion = "Ventas", // ¡CORREGIDO: CON 'S'!
                        FechaHoraTransaccion = DateTime.Now
                    };

                    Console.WriteLine($"DEBUG Transacción creada: TipoTransaccion='{transaccion.TipoTransaccion}'");

                    transacciones.Add(transaccion);
                }

                // Asignar transacciones a la venta
                venta.Transacciones = transacciones;

                Console.WriteLine($"Venta creada con {venta.Transacciones.Count} transacciones, cantidad total: {cantidadTotal}");

                // 3. Llamar al repositorio
                var ventaRegistrada = await _ventaRepository.Registrar(venta);

                Console.WriteLine($"Venta registrada exitosamente. ID: {ventaRegistrada.IdVenta}");
                return ventaRegistrada;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR en VentaService.Registrar: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Error interno en el servicio: {ex.Message}", ex);
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            try
            {
                var inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", null);
                var fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", null);
                return await _ventaRepository.Reporte(inicio, fin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener historial: {ex.Message}", ex);
            }
        }
    }
}
*/

/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;

        public VentaService(IVentaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== VENTA SERVICE: INICIANDO REGISTRO ===");
                Console.WriteLine($"Cliente: {modelo.Cliente}");
                Console.WriteLine($"IdFormPago: {modelo.IdFormPago}");
                Console.WriteLine($"IdUsuario: {modelo.IdUsuario}");
                Console.WriteLine($"TotalVenta: {modelo.TotalVenta}");
                Console.WriteLine($"Productos: {modelo.Productos?.Count ?? 0}");

                // Validaciones básicas
                if (modelo.Productos == null || modelo.Productos.Count == 0)
                    throw new Exception("La venta debe contener al menos un producto");

                // 1. Crear entidad Venta a partir del DTO (MANUALMENTE - SIN AUTOMAPPER)
                var venta = new Venta
                {
                    Cliente = modelo.Cliente ?? "CONSUMIDOR FINAL",
                    IdFormPago = modelo.IdFormPago,
                    IdUsuario = modelo.IdUsuario,
                    TotalVenta = modelo.TotalVenta,
                    FechaHoraVenta = DateTime.Now
                };

                // 2. Crear Transacciones para cada producto (MANUALMENTE)
                var transacciones = new List<Transaccione>();

                foreach (var productoDto in modelo.Productos)
                {
                    Console.WriteLine($"DEBUG Producto DTO: Id={productoDto.IdProducto}, Cantidad={productoDto.Cantidad}");

                    // ¡IMPORTANTE: "Ventas" con S!
                    var transaccion = new Transaccione
                    {
                        IdProducto = productoDto.IdProducto,
                        Cantidad = productoDto.Cantidad,
                        TipoTransaccion = "Ventas", // ¡CORREGIDO: CON 'S'!
                        FechaHoraTransaccion = DateTime.Now
                    };

                    Console.WriteLine($"DEBUG Transacción creada: TipoTransaccion='{transaccion.TipoTransaccion}'");

                    // Validación extra para asegurar
                    if (transaccion.TipoTransaccion != "Ventas")
                    {
                        Console.WriteLine($"¡ADVERTENCIA! Forzando TipoTransaccion a 'Ventas'");
                        transaccion.TipoTransaccion = "Ventas";
                    }

                    transacciones.Add(transaccion);
                }

                // Asignar transacciones a la venta
                venta.Transacciones = transacciones;

                Console.WriteLine($"Venta creada con {venta.Transacciones.Count} transacciones");

                // Debug: mostrar todas las transacciones
                for (int i = 0; i < venta.Transacciones.Count; i++)
                {
                    var t = venta.Transacciones.ElementAt(i);
                    Console.WriteLine($"Transacción[{i}]: Tipo='{t.TipoTransaccion}', Producto={t.IdProducto}, Cantidad={t.Cantidad}");
                }

                // 3. Llamar al repositorio
                var ventaRegistrada = await _ventaRepository.Registrar(venta);

                Console.WriteLine($"Venta registrada exitosamente. ID: {ventaRegistrada.IdVenta}");
                return ventaRegistrada;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR en VentaService.Registrar: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Error interno en el servicio: {ex.Message}", ex);
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            try
            {
                var inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", null);
                var fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", null);
                return await _ventaRepository.Reporte(inicio, fin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener historial: {ex.Message}", ex);
            }
        }
    }
}
*/


/*
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly FarmaciaTroyaContext _dbContext;

        public VentaService(FarmaciaTroyaContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Crear el encabezado de la Venta
                    Venta nuevaVenta = new Venta
                    {
                        Cliente = modelo.Cliente ?? "Público General",
                        IdFormPago = modelo.IdFormPago,
                        IdUsuario = modelo.IdUsuario == 0 ? 1 : modelo.IdUsuario,
                        TotalVenta = modelo.TotalVenta,
                        FechaHoraVenta = DateTime.Now,
                        CantidadProductosVenta = modelo.Productos.Sum(p => p.Cantidad),
                        IdPrecioProducto = modelo.Productos.FirstOrDefault()?.IdPrecioProducto
                    };

                    _dbContext.Ventas.Add(nuevaVenta);
                    await _dbContext.SaveChangesAsync();

                    // 2. Crear las Transacciones (Detalle que afecta inventario)
                    foreach (var item in modelo.Productos)
                    {
                        Transaccione t = new Transaccione
                        {
                            IdProducto = item.IdProducto,
                            IdVenta = nuevaVenta.IdVenta,
                            Cantidad = item.Cantidad * -1, // Negativo para descontar
                            TipoTransaccion = "Ventas",
                            FechaHoraTransaccion = DateTime.Now
                        };
                        _dbContext.Transacciones.Add(t);
                    }

                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return nuevaVenta;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception("Error interno en el servicio: " + ex.Message);
                }
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            DateTime f_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime f_fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

            return await _dbContext.Ventas
                .Where(v => v.FechaHoraVenta.Value.Date >= f_inicio.Date &&
                            v.FechaHoraVenta.Value.Date <= f_fin.Date)
                .Include(u => u.IdUsuarioNavigation)
                .Include(fp => fp.IdFormPagoNavigation)
                .OrderByDescending(v => v.IdVenta)
                .ToListAsync();
        }
    }
}
*/

/*
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class VentaService : IVentaService
    {
        private readonly FarmaciaTroyaContext _dbContext;

        public VentaService(FarmaciaTroyaContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Crear el encabezado de la Venta
                    Venta nuevaVenta = new Venta
                    {
                        Cliente = modelo.Cliente ?? "Público General",
                        IdFormPago = modelo.IdFormPago,
                        IdUsuario = modelo.IdUsuario == 0 ? 1 : modelo.IdUsuario, // Validación de ID de usuario
                        TotalVenta = modelo.TotalVenta,
                        FechaHoraVenta = DateTime.Now,
                        CantidadProductosVenta = modelo.Productos.Sum(p => p.Cantidad),
                        IdPrecioProducto = modelo.Productos.FirstOrDefault()?.IdPrecioProducto
                    };

                    _dbContext.Ventas.Add(nuevaVenta);
                    await _dbContext.SaveChangesAsync();

                    // 2. Crear las Transacciones (El detalle que resta stock)
                    foreach (var item in modelo.Productos)
                    {
                        Transaccione t = new Transaccione
                        {
                            IdProducto = item.IdProducto,
                            IdVenta = nuevaVenta.IdVenta,
                            Cantidad = item.Cantidad * -1, // Negativo para descontar inventario
                            TipoTransaccion = "Ventas",
                            FechaHoraTransaccion = DateTime.Now
                        };
                        _dbContext.Transacciones.Add(t);
                    }

                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return nuevaVenta;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception("Error al registrar la venta: " + ex.Message);
                }
            }
        }

        public async Task<List<Venta>> Historial(string fechaInicio, string fechaFin)
        {
            // Parseo robusto de fechas
            DateTime f_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime f_fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

            return await _dbContext.Ventas
                .Where(v => v.FechaHoraVenta.Value.Date >= f_inicio.Date &&
                            v.FechaHoraVenta.Value.Date <= f_fin.Date)
                .Include(u => u.IdUsuarioNavigation)
                .Include(fp => fp.IdFormPagoNavigation)
                .OrderByDescending(v => v.IdVenta)
                .ToListAsync();
        }
    }
}


*/