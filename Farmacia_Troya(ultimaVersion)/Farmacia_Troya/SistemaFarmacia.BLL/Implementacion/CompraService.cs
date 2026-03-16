using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.Entity;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class CompraService : ICompraService
    {
        private readonly IGenericRepository<Compra> _compraRepositorio;
        private readonly IGenericRepository<Transaccione> _transaccionRepositorio;
        private readonly IGenericRepository<PrecioProducto> _precioRepositorio;

        public CompraService(
            IGenericRepository<Compra> compraRepositorio,
            IGenericRepository<Transaccione> transaccionRepositorio,
            IGenericRepository<PrecioProducto> precioRepositorio)
        {
            _compraRepositorio = compraRepositorio;
            _transaccionRepositorio = transaccionRepositorio;
            _precioRepositorio = precioRepositorio;
        }

        public async Task<List<CompraListaDto>> Lista()
        {
            var query = await _compraRepositorio.Consultar();
            var lista = await query
                .Include(p => p.IdProveedorNavigation)
                .Include(t => t.Transacciones)
                    .ThenInclude(tr => tr.IdProductoNavigation)
                        .ThenInclude(m => m.IdMarcaNavigation)
                .Include(t => t.Transacciones)
                    .ThenInclude(tr => tr.IdProductoNavigation)
                        .ThenInclude(p => p.IdPresentacionNavigation)
                .ToListAsync();

            var precios = await _precioRepositorio.Consultar();
            var listaPrecios = await precios.ToListAsync();

            return lista.Select(item => {
                var transaccion = item.Transacciones.FirstOrDefault();
                var producto = transaccion?.IdProductoNavigation;

                var precioVentaObj = listaPrecios.FirstOrDefault(p =>
                    p.IdProducto == transaccion?.IdProducto &&
                    p.IdProveedor == item.IdProveedor);

                return new CompraListaDto
                {
                    IdCompra = item.IdCompra,
                    TotalCompra = item.TotalCompra,
                    CantidadProductosCompra = item.CantidadProductosCompra,
                    LoteInterno = item.LoteInterno,
                    LoteProveedor = item.LoteProveedor,
                    FechaHoraCompra = item.FechaHoraCompra,
                    fechaVencimiento = item.FechaVencimiento,
                    IdProveedor = item.IdProveedor,
                    NombreProveedor = item.IdProveedorNavigation?.NombreProveedor ?? "N/A",
                    IdProducto = transaccion?.IdProducto ?? 0,
                    NombreProducto = producto?.NombreProducto ?? "N/A",
                    NombreMarca = producto?.IdMarcaNavigation?.NombreMarca ?? "",
                    TipoPresentacion = producto?.IdPresentacionNavigation?.TipoPresentacion ?? "",
                    Precio = precioVentaObj?.Precio ?? 0m,
                    IdPrecioProducto = precioVentaObj?.IdPrecioProducto ?? 0
                };
            }).ToList();
        }

        public async Task<Compra> Crear(CompraRequestDto modelo)
        {
            try
            {
                // NOTA: Como 'modelo.Precio' es decimal y no decimal?, NO usamos ?? ni GetValueOrDefault
                int cantidad = modelo.CantidadProductosCompra ?? 0;

                Compra compra = new Compra
                {
                    IdProveedor = modelo.IdProveedor,
                    TotalCompra = modelo.Precio, // Asignación directa
                    CantidadProductosCompra = cantidad,
                    LoteInterno = modelo.LoteInterno,
                    LoteProveedor = modelo.LoteProveedor,
                    FechaHoraCompra = DateTime.Now,
                    FechaVencimiento = modelo.fechaVencimiento
                };

                Compra registrada = await _compraRepositorio.Crear(compra);

                if (registrada.IdCompra != 0)
                {
                    await _transaccionRepositorio.Crear(new Transaccione
                    {
                        IdProducto = modelo.IdProducto,
                        IdCompra = registrada.IdCompra,
                        Cantidad = cantidad,
                        TipoTransaccion = "Compras",
                        FechaHoraTransaccion = DateTime.Now
                    });

                    await GuardarPrecioVenta(modelo.IdProducto, modelo.IdProveedor, modelo.PrecioVenta);
                }
                return registrada;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        public async Task<Compra> Editar(CompraRequestDto modelo)
        {
            try
            {
                if (modelo.IdProducto <= 0) throw new Exception("Seleccione un producto válido.");

                Compra encontrada = await _compraRepositorio.Obtener(c => c.IdCompra == modelo.IdCompra);
                if (encontrada == null) throw new Exception("Compra no encontrada.");

                int cantidad = modelo.CantidadProductosCompra ?? 0;

                encontrada.IdProveedor = modelo.IdProveedor;
                encontrada.TotalCompra = modelo.Precio; // Asignación directa
                encontrada.CantidadProductosCompra = cantidad;
                encontrada.LoteInterno = modelo.LoteInterno;
                encontrada.LoteProveedor = modelo.LoteProveedor;
                encontrada.FechaVencimiento = modelo.fechaVencimiento;

                await _compraRepositorio.Editar(encontrada);

                var queryT = await _transaccionRepositorio.Consultar(t => t.IdCompra == encontrada.IdCompra);
                Transaccione transaccion = queryT.FirstOrDefault();

                if (transaccion != null)
                {
                    transaccion.IdProducto = modelo.IdProducto;
                    transaccion.Cantidad = cantidad;
                    await _transaccionRepositorio.Editar(transaccion);
                }

                await GuardarPrecioVenta(modelo.IdProducto, modelo.IdProveedor, modelo.PrecioVenta);
                return encontrada;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en BD: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var compraEncontrada = await _compraRepositorio.Obtener(c => c.IdCompra == id);
                if (compraEncontrada == null) return false;

                var queryTransaccion = await _transaccionRepositorio.Consultar(t => t.IdCompra == id);
                var transaccionAsociada = queryTransaccion.FirstOrDefault();

                if (transaccionAsociada != null)
                    await _transaccionRepositorio.Eliminar(transaccionAsociada);

                return await _compraRepositorio.Eliminar(compraEncontrada);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar: " + ex.Message);
            }
        }

        private async Task GuardarPrecioVenta(int idProducto, int idProveedor, decimal precioVenta)
        {
            var pQuery = await _precioRepositorio.Consultar(p => p.IdProducto == idProducto && p.IdProveedor == idProveedor);
            PrecioProducto precioExistente = pQuery.FirstOrDefault();

            if (precioExistente != null)
            {
                precioExistente.Precio = precioVenta;
                await _precioRepositorio.Editar(precioExistente);
            }
            else
            {
                await _precioRepositorio.Crear(new PrecioProducto
                {
                    IdProducto = idProducto,
                    IdProveedor = idProveedor,
                    Precio = precioVenta
                });
            }
        }
    }
}

/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.Entity;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class CompraService : ICompraService
    {
        private readonly IGenericRepository<Compra> _compraRepositorio;
        private readonly IGenericRepository<Transaccione> _transaccionRepositorio;
        private readonly IGenericRepository<PrecioProducto> _precioRepositorio;

        public CompraService(
            IGenericRepository<Compra> compraRepositorio,
            IGenericRepository<Transaccione> transaccionRepositorio,
            IGenericRepository<PrecioProducto> precioRepositorio)
        {
            _compraRepositorio = compraRepositorio;
            _transaccionRepositorio = transaccionRepositorio;
            _precioRepositorio = precioRepositorio;
        }

        public async Task<List<CompraListaDto>> Lista()
        {
            var query = await _compraRepositorio.Consultar();
            var lista = await query
                .Include(p => p.IdProveedorNavigation)
                .Include(t => t.Transacciones)
                    .ThenInclude(tr => tr.IdProductoNavigation)
                        .ThenInclude(m => m.IdMarcaNavigation)
                .Include(t => t.Transacciones)
                    .ThenInclude(tr => tr.IdProductoNavigation)
                        .ThenInclude(p => p.IdPresentacionNavigation)
                .ToListAsync();

            var precios = await _precioRepositorio.Consultar();
            var listaPrecios = await precios.ToListAsync();

            return lista.Select(item => {
                var transaccion = item.Transacciones.FirstOrDefault();
                var producto = transaccion?.IdProductoNavigation;

                var precioVentaObj = listaPrecios.FirstOrDefault(p =>
                    p.IdProducto == transaccion?.IdProducto &&
                    p.IdProveedor == item.IdProveedor);

                return new CompraListaDto
                {
                    IdCompra = item.IdCompra,
                    TotalCompra = item.TotalCompra,
                    CantidadProductosCompra = item.CantidadProductosCompra,
                    LoteInterno = item.LoteInterno,
                    LoteProveedor = item.LoteProveedor,
                    FechaHoraCompra = item.FechaHoraCompra,
                    fechaVencimiento = item.FechaVencimiento,
                    IdProveedor = item.IdProveedor,
                    NombreProveedor = item.IdProveedorNavigation?.NombreProveedor ?? "N/A",
                    IdProducto = transaccion?.IdProducto ?? 0,
                    NombreProducto = producto?.NombreProducto ?? "N/A",
                    NombreMarca = producto?.IdMarcaNavigation?.NombreMarca ?? "",
                    TipoPresentacion = producto?.IdPresentacionNavigation?.TipoPresentacion ?? "",
                    Precio = precioVentaObj?.Precio ?? 0,
                    IdPrecioProducto = precioVentaObj?.IdPrecioProducto ?? 0
                };
            }).ToList();
        }

        public async Task<Compra> Crear(CompraRequestDto modelo)
        {
            try
            {
                Compra compra = new Compra
                {
                    IdProveedor = modelo.IdProveedor,
                    TotalCompra = modelo.Precio,
                    CantidadProductosCompra = modelo.CantidadProductosCompra ?? 0,
                    LoteInterno = modelo.LoteInterno,
                    LoteProveedor = modelo.LoteProveedor,
                    FechaHoraCompra = DateTime.Now,
                    FechaVencimiento = modelo.fechaVencimiento
                };

                Compra registrada = await _compraRepositorio.Crear(compra);

                if (registrada.IdCompra != 0)
                {
                    await _transaccionRepositorio.Crear(new Transaccione
                    {
                        IdProducto = modelo.IdProducto,
                        IdCompra = registrada.IdCompra,
                        Cantidad = modelo.CantidadProductosCompra ?? 0,
                        TipoTransaccion = "Compras",
                        FechaHoraTransaccion = DateTime.Now
                    });

                    await GuardarPrecioVenta(modelo.IdProducto, modelo.IdProveedor, modelo.PrecioVenta);
                }
                return registrada;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        public async Task<bool> Eliminar(int id) // Cambiado a 'id'
        {
            try
            {
                // 1. Buscamos la compra
                var compraEncontrada = await _compraRepositorio.Obtener(c => c.IdCompra == id);

                if (compraEncontrada == null)
                    throw new Exception("No se encontró la compra con el ID: " + id);

                // 2. Eliminamos transacciones asociadas
                var queryTransaccion = await _transaccionRepositorio.Consultar(t => t.IdCompra == id);
                var transaccionAsociada = queryTransaccion.FirstOrDefault();

                if (transaccionAsociada != null)
                {
                    await _transaccionRepositorio.Eliminar(transaccionAsociada);
                }

                // 3. Eliminamos la compra
                return await _compraRepositorio.Eliminar(compraEncontrada);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar: " + ex.Message);
            }
        }

        public async Task<Compra> Editar(CompraRequestDto modelo)
        {
            try
            {
                if (modelo.IdProducto <= 0) throw new Exception("Seleccione un producto válido.");

                Compra encontrada = await _compraRepositorio.Obtener(c => c.IdCompra == modelo.IdCompra);
                if (encontrada == null) throw new Exception("Compra no encontrada.");

                encontrada.IdProveedor = modelo.IdProveedor;
                encontrada.TotalCompra = modelo.Precio;
                encontrada.CantidadProductosCompra = modelo.CantidadProductosCompra ?? 0;
                encontrada.LoteInterno = modelo.LoteInterno;
                encontrada.LoteProveedor = modelo.LoteProveedor;
                encontrada.FechaVencimiento = modelo.fechaVencimiento;

                await _compraRepositorio.Editar(encontrada);

                var queryT = await _transaccionRepositorio.Consultar(t => t.IdCompra == encontrada.IdCompra);
                Transaccione transaccion = queryT.FirstOrDefault();

                if (transaccion != null)
                {
                    transaccion.IdProducto = modelo.IdProducto;
                    transaccion.Cantidad = modelo.CantidadProductosCompra ?? 0;
                    transaccion.TipoTransaccion = "Compras";
                    await _transaccionRepositorio.Editar(transaccion);
                }
                else
                {
                    await _transaccionRepositorio.Crear(new Transaccione
                    {
                        IdProducto = modelo.IdProducto,
                        IdCompra = encontrada.IdCompra,
                        Cantidad = modelo.CantidadProductosCompra ?? 0,
                        TipoTransaccion = "Compras",
                        FechaHoraTransaccion = DateTime.Now
                    });
                }

                await GuardarPrecioVenta(modelo.IdProducto, modelo.IdProveedor, modelo.PrecioVenta);
                return encontrada;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en BD: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private async Task GuardarPrecioVenta(int idProducto, int idProveedor, decimal precioVenta)
        {
            var pQuery = await _precioRepositorio.Consultar(p => p.IdProducto == idProducto && p.IdProveedor == idProveedor);
            PrecioProducto precioExistente = pQuery.FirstOrDefault();

            if (precioExistente != null)
            {
                precioExistente.Precio = precioVenta;
                await _precioRepositorio.Editar(precioExistente);
            }
            else
            {
                await _precioRepositorio.Crear(new PrecioProducto
                {
                    IdProducto = idProducto,
                    IdProveedor = idProveedor,
                    Precio = precioVenta
                });
            }
        }
    }
}

*/