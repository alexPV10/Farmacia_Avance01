using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface ICargoService
    {
        Task<List<Cargo>> Listar();
    }
}



/*
********************************************************************************************
Define la tarea de obtener la lista de puestos o roles disponibles en la farmacia 
(ej. Administrador, Vendedor, etc). Es necesaria para que, al crear un 
usuario, podamos elegir su cargo desde una lista desplegable.

CONEXIONES CLAVE:
1. UsuarioController: La usa para llenar los combos (selects) de la pagina web.
2. CargoService (Implementacion): Es la clase que va a la base de datos a traer los nombres.
********************************************************************************************
*/