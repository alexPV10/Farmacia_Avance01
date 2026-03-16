using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaFarmacia.Entity;

namespace SistemaFarmacia.DAL.Interfaces
{
    public interface ICargoRepository
    {
        Task<List<Cargo>> Listar();
    }
}


/*
********************************************************************************************
- QUE HACE: Declara la funcion necesaria para listar los roles del personal.
- CONEXIONES: Es el puente entre el servicio de cargos y su implementacion real en base de datos.
********************************************************************************************
*/