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
    public class ProductoService : IProductoService
    {
        private readonly IGenericRepository<Producto> _ProductoRespositorio;
        private readonly IGenericRepository<Transaccione> _TransaccioneRespositorio;

        public ProductoService(
            IGenericRepository<Producto> productoRespositorio,
            IGenericRepository<Transaccione> transaccioneRespositorio)
        {
            _ProductoRespositorio = productoRespositorio;
            _TransaccioneRespositorio = transaccioneRespositorio;
        }

        public async Task<List<ProductoListaDto>> Lista()
        {
            try
            {
                // Obtenemos la consulta base
                IQueryable<Producto> query = await _ProductoRespositorio.Consultar();

                // Aplicamos los Includes para traer los datos de las tablas relacionadas (JOINs)
                return await query
                    .Include(p => p.IdMarcaNavigation)
                    .Include(p => p.IdPresentacionNavigation)
                    .Include(p => p.PrecioProductos)
                    .Include(p => p.Transacciones)
                        .ThenInclude(t => t.IdCompraNavigation)
                    .Select(p => new ProductoListaDto
                    {
                        IdProducto = p.IdProducto,
                        NombreProducto = p.NombreProducto,
                        Descripcion = p.Descripcion ?? "Sin descripción",
                        Ubicacion = p.Ubicacion ?? "No asignada",
                        IdMarca = p.IdMarca,
                        NombreMarca = p.IdMarcaNavigation != null ? p.IdMarcaNavigation.NombreMarca : "Sin Marca",
                        IdPresentacion = p.IdPresentacion,
                        NombrePresentacion = p.IdPresentacionNavigation != null ? p.IdPresentacionNavigation.TipoPresentacion : "Sin Presentación",

                        // CÁLCULO DINÁMICO DE STOCK (Suma de transacciones)
                        Cantidad = p.Transacciones.Sum(t => (int?)t.Cantidad) ?? 0,

                        // OBTENER PRECIO MÁS RECIENTE
                        Precio = p.PrecioProductos
                            .OrderByDescending(pp => pp.IdPrecioProducto)
                            .Select(pp => pp.Precio)
                            .FirstOrDefault(),

                        // DATOS DE LA ÚLTIMA COMPRA (Lote y Vencimiento)
                        FechaVencimiento = p.Transacciones
                            .Where(t => t.TipoTransaccion == "Compras" && t.IdCompraNavigation != null)
                            .OrderByDescending(t => t.FechaHoraTransaccion)
                            .Select(t => t.IdCompraNavigation.FechaVencimiento)
                            .FirstOrDefault(),

                        LoteInterno = p.Transacciones
                            .Where(t => t.TipoTransaccion == "Compras" && t.IdCompraNavigation != null)
                            .OrderByDescending(t => t.FechaHoraTransaccion)
                            .Select(t => t.IdCompraNavigation.LoteInterno)
                            .FirstOrDefault(),

                        PuedeEditar = true,
                        PuedeEliminar = !p.Transacciones.Any() // Solo eliminar si no tiene movimientos
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar la lista de productos: " + ex.Message);
            }
        }

        public async Task<List<Producto>> Buscar(string busqueda)
        {
            IQueryable<Producto> query = await _ProductoRespositorio.Consultar(p =>
                p.NombreProducto.Contains(busqueda) ||
                (p.IdMarcaNavigation != null && p.IdMarcaNavigation.NombreMarca.Contains(busqueda))
            );

            return await query
                .Include(p => p.IdMarcaNavigation)
                .Include(p => p.PrecioProductos)
                .Include(p => p.Transacciones)
                .ToListAsync();
        }

        public async Task<Producto> Crear(Producto entidad) => await _ProductoRespositorio.Crear(entidad);

        public async Task<Producto> Editar(Producto entidad)
        {
            await _ProductoRespositorio.Editar(entidad);
            return entidad;
        }

        public async Task<bool> Eliminar(int idProducto)
        {
            var p = await _ProductoRespositorio.Obtener(x => x.IdProducto == idProducto);
            return await _ProductoRespositorio.Eliminar(p);
        }

        public async Task<bool> PuedeEditar(int idProducto) => true;
        public async Task<bool> PuedeEliminar(int idProducto) => true;
    }
}

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaFarmacia.Entity;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.BLL.Interfaces;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.BLL.Models;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class ProductoService : IProductoService
    {
        private readonly IGenericRepository<Producto> _ProductoRespositorio;
        private readonly IGenericRepository<Transaccione> _TransaccioneRespositorio;

        public ProductoService(IGenericRepository<Producto> productoRespositorio, IGenericRepository<Transaccione> transaccioneRespositorio)
        {
            _ProductoRespositorio = productoRespositorio;
            _TransaccioneRespositorio = transaccioneRespositorio;
        }

        public async Task<List<ProductoListaDto>> Lista()
        {
            try
            {
                IQueryable<Producto> query = await _ProductoRespositorio.Consultar();

                query = query
                    .Include(p => p.IdMarcaNavigation)
                    .Include(p => p.IdPresentacionNavigation)
                    .Include(p => p.PrecioProductos)
                    .Include(p => p.Transacciones)
                        .ThenInclude(t => t.IdCompraNavigation);

                var lista = await query.Select(p => new ProductoListaDto
                {
                    IdProducto = p.IdProducto,
                    NombreProducto = p.NombreProducto,
                    Descripcion = p.Descripcion,
                    Ubicacion = p.Ubicacion,
                    IdMarca = p.IdMarca,
                    NombreMarca = p.IdMarcaNavigation != null ? p.IdMarcaNavigation.NombreMarca : "Sin Marca",
                    IdPresentacion = p.IdPresentacion,
                    NombrePresentacion = p.IdPresentacionNavigation != null ? p.IdPresentacionNavigation.TipoPresentacion : "Sin Presentación",
                    Cantidad = p.Transacciones.Sum(t => (int?)t.Cantidad) ?? 0,
                    Precio = p.PrecioProductos
                        .OrderByDescending(pp => pp.IdPrecioProducto)
                        .Select(pp => pp.Precio)
                        .FirstOrDefault(),
                    FechaVencimiento = p.Transacciones
                        .Where(t => t.TipoTransaccion == "Compra" && t.IdCompraNavigation != null)
                        .OrderByDescending(t => t.FechaHoraTransaccion)
                        .Select(t => t.IdCompraNavigation.FechaVencimiento)
                        .FirstOrDefault(),
                    // LoteInterno: string a string
                    LoteInterno = p.Transacciones
                        .Where(t => t.TipoTransaccion == "Compra" && t.IdCompraNavigation != null)
                        .OrderByDescending(t => t.FechaHoraTransaccion)
                        .Select(t => t.IdCompraNavigation.LoteInterno)
                        .FirstOrDefault()
                }).ToListAsync();

                foreach (var item in lista)
                {
                    item.PuedeEliminar = (item.Cantidad ?? 0) <= 0;
                    item.PuedeEditar = (item.Cantidad ?? 0) <= 0 && (item.Precio ?? 0) <= 0;
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la lista de productos: {ex.Message}");
            }
        }

        public async Task<List<Producto>> Buscar(string busqueda)
        {
            // Filtra productos que contengan la búsqueda y tengan stock (sumando transacciones)
            IQueryable<Producto> query = await _productoRepository.Consultar(p =>
                p.NombreProducto.Contains(busqueda) || p.IdMarcaNavigation.NombreMarca.Contains(busqueda)
            );

            return query.Include(m => m.IdMarcaNavigation).ToList();
        }

        public async Task<Producto> Crear(Producto entidad)
        {
            try
            {
                Producto producto_creado = await _ProductoRespositorio.Crear(entidad);
                if (producto_creado.IdProducto == 0)
                    throw new TaskCanceledException("No se pudo crear el producto.");

                return await (await _ProductoRespositorio.Consultar(p => p.IdProducto == producto_creado.IdProducto))
                    .Include(p => p.IdMarcaNavigation)
                    .Include(p => p.IdPresentacionNavigation)
                    .FirstAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear producto", ex);
            }
        }

        public async Task<Producto> Editar(Producto entidad)
        {
            try
            {
                var productoEncontrado = await _ProductoRespositorio.Obtener(p => p.IdProducto == entidad.IdProducto);
                if (productoEncontrado == null) throw new TaskCanceledException("El producto no existe.");

                productoEncontrado.NombreProducto = entidad.NombreProducto;
                productoEncontrado.Descripcion = entidad.Descripcion;
                productoEncontrado.Ubicacion = entidad.Ubicacion;
                productoEncontrado.IdMarca = entidad.IdMarca;
                productoEncontrado.IdPresentacion = entidad.IdPresentacion;

                bool respuesta = await _ProductoRespositorio.Editar(productoEncontrado);
                if (!respuesta) throw new TaskCanceledException("No se pudo modificar el producto.");

                return productoEncontrado;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar producto", ex);
            }
        }

        public async Task<bool> Eliminar(int idProducto)
        {
            try
            {
                var productoEncontrado = await _ProductoRespositorio.Obtener(p => p.IdProducto == idProducto);
                if (productoEncontrado == null) throw new TaskCanceledException("El producto no existe.");

                var tieneMovimientos = (await _TransaccioneRespositorio.Consultar(t => t.IdProducto == idProducto)).Any();
                if (tieneMovimientos) throw new TaskCanceledException("No se puede eliminar: tiene movimientos asociados.");

                return await _ProductoRespositorio.Eliminar(productoEncontrado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar: {ex.Message}");
            }
        }

        public async Task<bool> PuedeEditar(int idProducto) { return true; }
        public async Task<bool> PuedeEliminar(int idProducto) { return true; }
    }
}*/