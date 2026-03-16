using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface ICompraService
    {
        Task<List<CompraListaDto>> Lista();
        Task<Compra> Crear(CompraRequestDto entidad);
        Task<Compra> Editar(CompraRequestDto entidad); // Actualizado a CompraRequestDto

        Task<bool> Eliminar(int id); // Cambiado a 'id'
    }
}



/*
********************************************************************************************
Define las reglas de negocio para el ingreso de mercancia. Establece los metodos 
necesarios para listar, crear, editar y eliminar compras, asegurando que se utilicen 
DTOs para el intercambio de informacion entre la web y la logica.

CONEXIONES CLAVE:
1. CompraService.cs (BLL): Implementa la logica real (ajuste de stock y precios).
2. ComprasController (Web): Consume estos metodos para procesar las peticiones del usuario.
3. CompraRequestDto / CompraListaDto: Formatos de datos obligatorios para estas tareas.
********************************************************************************************
*/