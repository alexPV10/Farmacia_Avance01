using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Models;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface INegocioService
    {
        /* obtiene los datos del negocio
           si no hay registro devuelve un objeto con valores por defecto */
        Task<NegocioDto> Obtener();

        /* guarda o actualiza los datos del negocio
           requiere el id del usuario que hace la modificacion para validar permisos y se devolvera
           una respuesta con estado, mensaje y el objeto guardado */
        Task<NegocioResponseDto> Guardar(NegocioDto modelo, int idUsuario);
    }
}