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