using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IVentaService
    {
        Task<Venta> Registrar(VentaRequestDto modelo);
        Task<List<Venta>> Historial(string fechaInicio, string fechaFin);
    }
}