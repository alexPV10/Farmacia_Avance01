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



/*
********************************************************************************************
Es el manual de instrucciones para el proceso de ventas. Define dos tareas vitales:
1. Registrar: La accion de procesar una venta nueva, descontar stock y guardar el ticket.
2. Historial: La capacidad de mirar hacia atras y ver que se vendio en dias pasados.

CONEXIONES CLAVE:
1. VentaRequestDto: El paquete de datos que trae la lista de productos que el cliente 
   esta comprando en ese momento.
2. Venta (Entity): El formato final en el que se guarda la informacion en la base de datos.
********************************************************************************************
*/