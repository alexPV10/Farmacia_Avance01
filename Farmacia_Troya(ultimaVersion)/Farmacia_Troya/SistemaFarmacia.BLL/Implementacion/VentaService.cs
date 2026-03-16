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
        private readonly IClienteService _clienteService; // NUEVO

        public VentaService(
            IVentaRepository ventaRepository,
            IGenericRepository<PrecioProducto> precioProductoRepository,
            IClienteService clienteService) // NUEVO PARÁMETRO
        {
            _ventaRepository = ventaRepository;
            _precioProductoRepository = precioProductoRepository;
            _clienteService = clienteService;
        }

        public async Task<Venta> Registrar(VentaRequestDto modelo)
        {
            try
            {
                Console.WriteLine("=== VENTA SERVICE: REGISTRO ===");

                // Validaciones
                if (modelo.Productos == null || modelo.Productos.Count == 0)
                    throw new Exception("La venta debe contener al menos un producto");

                // Si no se especifica cliente, usar CONSUMIDOR FINAL
                if (!modelo.IdCliente.HasValue || modelo.IdCliente.Value == 0)
                {
                    var consumidorFinal = await _clienteService.ObtenerConsumidorFinal();
                    modelo.IdCliente = consumidorFinal.IdCliente;
                    Console.WriteLine($"Usando Consumidor Final: ID={modelo.IdCliente}");
                }

                // OBTENER EL IdPrecioProducto REAL para cada producto
                var productosConPrecio = new List<(int IdProducto, int Cantidad, decimal Precio, int IdPrecioProducto)>();

                foreach (var producto in modelo.Productos)
                {
                    var idPrecioProductoReal = await ObtenerIdPrecioProductoActual(producto.IdProducto);

                    if (!idPrecioProductoReal.HasValue)
                    {
                        throw new Exception($"No se encontró precio para el producto ID: {producto.IdProducto}");
                    }

                    productosConPrecio.Add((producto.IdProducto, producto.Cantidad, producto.Precio, idPrecioProductoReal.Value));

                    Console.WriteLine($"Producto: ID={producto.IdProducto}, Cantidad={producto.Cantidad}, Precio={producto.Precio}, IdPrecioProductoReal={idPrecioProductoReal.Value}");
                }

                // AGRUPAR productos por IdPrecioProducto REAL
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

                    int cantidadTotalGrupo = productosGrupo.Sum(p => p.Cantidad);
                    decimal totalGrupo = productosGrupo.Sum(p => p.Precio * p.Cantidad);

                    Console.WriteLine($"Creando venta: IdPrecioProducto={idPrecioProducto}, Cantidad={cantidadTotalGrupo}, Total={totalGrupo}");

                    // Crear entidad Venta para este grupo
                    var venta = new Venta
                    {
                        IdCliente = modelo.IdCliente.Value, // NUEVO: ID del cliente
                        IdFormPago = modelo.IdFormPago,
                        IdUsuario = modelo.IdUsuario,
                        TotalVenta = totalGrupo,
                        FechaHoraVenta = DateTime.Now,
                        CantidadProductosVenta = cantidadTotalGrupo,
                        IdPrecioProducto = idPrecioProducto
                    };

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