using SistemaFarmacia.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IPresentacionService
    {
        Task<List<Presentacione>> Lista();

        Task<Presentacione> Crear(Presentacione entidad);

        Task<Presentacione> Editar(Presentacione entidad);

        Task<bool> Eliminar (int idPresentacion);
    }
}

/*
********************************************************************************************
Gestiona las formas farmaceuticas (Tabletas, Jarabes, etc.). Este archivo es el punto de 
contacto entre el navegador del usuario y la logica interna del sistema. Recibe datos, 
los valida y devuelve respuestas estandarizadas.

CONEXIONES CLAVE Y PARA QUE SIRVEN:

1. IPresentacionService e Interfaz: 
   - El controlador llama a la Interfaz para pedir cambios. Esta a su vez activa a 
     "PresentacionService.cs", donde se decide si la operacion es permitida.

2. IGenericRepository (DAL): 
   - Aunque el controlador no lo ve directamente, el servicio lo usa para hablar con 
     SQL Server. Es el encargado de hacer el INSERT, UPDATE o DELETE real.

3. Presentacione (Entity): 
   - Es el "molde" real de la base de datos. Se usa para que el sistema sepa 
     exactamente que columnas afectar en la tabla de SQL.

4. VMPresentacione (ViewModel): 
   - Es el "molde" de la vista. Se usa para mostrar la informacion en las tablas 
     web de forma segura y ligera, sin exponer toda la base de datos.

5. AutoMapper: 
   - Crucial aqui. Convierte el VMPresentacione que viene de la web en una 
     Presentacione (Entity) que el servicio y el repositorio puedan guardar.
********************************************************************************************
*/