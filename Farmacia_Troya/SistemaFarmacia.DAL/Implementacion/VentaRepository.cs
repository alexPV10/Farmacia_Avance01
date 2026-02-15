using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.DAL.DBContext;
using SistemaFarmacia.Entity;
using sistemaFarmacia.DAL.Implementacion;

namespace SistemaFarmacia.DAL.Implementacion
{
    public class VentaRepository : GenericRepository<Venta>, IVentaRepository
    {
        private readonly FarmaciaTroyaContext _dbContext;

        public VentaRepository(FarmaciaTroyaContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Venta> Registrar(Venta entidad)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    Console.WriteLine("=== REPOSITORIO: INICIANDO REGISTRO ===");
                    Console.WriteLine($"Cliente: {entidad.Cliente}");
                    Console.WriteLine($"DocumentoCliente: {entidad.DocumentoCliente ?? "(null)"}"); // NUEVO DEBUG
                    Console.WriteLine($"ID Forma Pago: {entidad.IdFormPago}");
                    Console.WriteLine($"ID Usuario: {entidad.IdUsuario}");
                    Console.WriteLine($"Total: {entidad.TotalVenta}");
                    Console.WriteLine($"CantidadProductosVenta recibida: {entidad.CantidadProductosVenta}");
                    Console.WriteLine($"IdPrecioProducto recibido: {entidad.IdPrecioProducto}");
                    Console.WriteLine($"Transacciones recibidas: {entidad.Transacciones?.Count ?? 0}");

                    // DEBUG: Mostrar todas las transacciones recibidas
                    if (entidad.Transacciones != null)
                    {
                        int i = 0;
                        foreach (var t in entidad.Transacciones)
                        {
                            Console.WriteLine($"Transacción recibida[{i++}]: Tipo='{t.TipoTransaccion}', Producto={t.IdProducto}, Cantidad={t.Cantidad}");
                        }
                    }

                    // 1. Verificar que la forma de pago existe
                    var formaPagoExiste = await _dbContext.Formaspagos
                        .AnyAsync(f => f.IdFormPago == entidad.IdFormPago);

                    if (!formaPagoExiste)
                        throw new Exception($"La forma de pago con ID {entidad.IdFormPago} no existe");

                    // 2. Verificar que el usuario existe
                    var usuarioExiste = await _dbContext.Usuarios
                        .AnyAsync(u => u.IdUsuario == entidad.IdUsuario);

                    if (!usuarioExiste)
                        throw new Exception($"El usuario con ID {entidad.IdUsuario} no existe");

                    // 3. Guardar la venta principal (CON TODOS LOS CAMPOS INCLUYENDO DocumentoCliente)
                    Console.WriteLine("Guardando venta principal...");

                    // ¡CORREGIDO: AHORA CON DocumentoCliente!
                    var ventaParaGuardar = new Venta
                    {
                        Cliente = entidad.Cliente,
                        DocumentoCliente = entidad.DocumentoCliente, // ¡ESTA ES LA LÍNEA FALTANTE!
                        IdFormPago = entidad.IdFormPago,
                        IdUsuario = entidad.IdUsuario,
                        TotalVenta = entidad.TotalVenta,
                        FechaHoraVenta = entidad.FechaHoraVenta ?? DateTime.Now,
                        CantidadProductosVenta = entidad.CantidadProductosVenta,
                        IdPrecioProducto = entidad.IdPrecioProducto
                    };

                    _dbContext.Ventas.Add(ventaParaGuardar);
                    await _dbContext.SaveChangesAsync();

                    Console.WriteLine($"✅ Venta guardada. ID generado: {ventaParaGuardar.IdVenta}");
                    Console.WriteLine($"✅ Cliente guardado: {ventaParaGuardar.Cliente}");
                    Console.WriteLine($"✅ DocumentoCliente guardado: {ventaParaGuardar.DocumentoCliente ?? "(null)"}");
                    Console.WriteLine($"✅ CantidadProductosVenta guardada: {ventaParaGuardar.CantidadProductosVenta}");
                    Console.WriteLine($"✅ IdPrecioProducto guardado: {ventaParaGuardar.IdPrecioProducto}");

                    // 4. Procesar transacciones (detalles)
                    var transaccionesParaGuardar = new List<Transaccione>();

                    if (entidad.Transacciones != null && entidad.Transacciones.Any())
                    {
                        Console.WriteLine($"Procesando {entidad.Transacciones.Count} transacciones...");

                        var transaccionesRecibidas = entidad.Transacciones.ToList();

                        for (int index = 0; index < transaccionesRecibidas.Count; index++)
                        {
                            var transaccionRecibida = transaccionesRecibidas[index];

                            if (!transaccionRecibida.IdProducto.HasValue)
                            {
                                throw new Exception($"Transacción[{index}]: ID de producto no válido");
                            }

                            int idProducto = transaccionRecibida.IdProducto.Value;

                            // Verificar que el producto existe
                            var productoExiste = await _dbContext.Productos
                                .AnyAsync(p => p.IdProducto == idProducto);

                            if (!productoExiste)
                                throw new Exception($"Transacción[{index}]: El producto con ID {idProducto} no existe");

                            // Calcular stock disponible
                            int stockDisponible = await _dbContext.Transacciones
                                .Where(t => t.IdProducto == idProducto)
                                .SumAsync(t => t.Cantidad ?? 0);

                            int cantidadVenta = Math.Abs(transaccionRecibida.Cantidad ?? 0); // Usar valor absoluto

                            Console.WriteLine($"Producto ID: {idProducto}, Stock: {stockDisponible}, Venta: {cantidadVenta}");

                            if (stockDisponible < cantidadVenta)
                            {
                                var nombreProducto = await _dbContext.Productos
                                    .Where(p => p.IdProducto == idProducto)
                                    .Select(p => p.NombreProducto)
                                    .FirstOrDefaultAsync();

                                throw new Exception($"Stock insuficiente para '{nombreProducto}'. Disponible: {stockDisponible}, Solicitado: {cantidadVenta}");
                            }

                            // Crear NUEVA transacción de venta (salida de stock)
                            var nuevaTransaccion = new Transaccione
                            {
                                TipoTransaccion = "Ventas",
                                FechaHoraTransaccion = DateTime.Now,
                                IdProducto = idProducto,
                                IdVenta = ventaParaGuardar.IdVenta,
                                Cantidad = -cantidadVenta // ¡NEGATIVO para venta!
                            };

                            Console.WriteLine($"Nueva Transacción[{index}]: Tipo='{nuevaTransaccion.TipoTransaccion}', Producto={nuevaTransaccion.IdProducto}, Cantidad={nuevaTransaccion.Cantidad}");

                            transaccionesParaGuardar.Add(nuevaTransaccion);
                        }

                        // Guardar todas las transacciones de una vez
                        if (transaccionesParaGuardar.Any())
                        {
                            _dbContext.Transacciones.AddRange(transaccionesParaGuardar);
                            await _dbContext.SaveChangesAsync();
                            Console.WriteLine($"✅ {transaccionesParaGuardar.Count} transacciones guardadas");
                        }
                    }

                    await transaction.CommitAsync();

                    // Asignar las transacciones guardadas a la venta para retornar
                    ventaParaGuardar.Transacciones = transaccionesParaGuardar;

                    Console.WriteLine("=== ✅ VENTA REGISTRADA EXITOSAMENTE ===");
                    return ventaParaGuardar;
                }
                catch (DbUpdateException dbEx)
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine($"❌ ERROR DbUpdateException: {dbEx.Message}");

                    if (dbEx.InnerException != null)
                    {
                        Console.WriteLine($"Inner Exception: {dbEx.InnerException.Message}");
                    }

                    throw new Exception($"Error en base de datos: {dbEx.InnerException?.Message ?? dbEx.Message}");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine($"❌ ERROR General: {ex.Message}");
                    Console.WriteLine($"StackTrace: {ex.StackTrace}");

                    throw;
                }
            }
        }

        public async Task<List<Venta>> Reporte(DateTime FechaInicio, DateTime FechaFin)
        {
            try
            {
                var reporteVentas = await _dbContext.Ventas
                    .Where(v => v.FechaHoraVenta >= FechaInicio && v.FechaHoraVenta <= FechaFin)
                    .Select(v => new Venta
                    {
                        IdVenta = v.IdVenta,
                        FechaHoraVenta = v.FechaHoraVenta,
                        TotalVenta = v.TotalVenta,
                        IdUsuario = v.IdUsuario,
                        Cliente = v.Cliente,
                        DocumentoCliente = v.DocumentoCliente, // Incluir DocumentoCliente
                        CantidadProductosVenta = v.CantidadProductosVenta,
                        IdPrecioProducto = v.IdPrecioProducto
                    })
                    .ToListAsync();

                return reporteVentas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el reporte de ventas", ex);
            }
        }
    }
}




/*
********************************************************************************************
- QUE HACE: Registra ventas complejas usando "Transacciones de BD". Asegura que si se 
  guarda la venta, tambien se descuente el stock; si algo falla, no guarda nada (Rollback).
- CONEXIONES: 
  1. Hereda de 'GenericRepository' pero añade logica especial de cobro.
  2. Impacta simultaneamente las tablas 'Ventas' y 'Transacciones' (Inventario).
********************************************************************************************
*/