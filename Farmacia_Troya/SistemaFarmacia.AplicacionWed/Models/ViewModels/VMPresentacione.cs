namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMPresentacione
    {
        public int IdPresentacion { get; set; }

        public string? TipoPresentacion { get; set; }
    }
}


/* RESUMEN DEL VIEWMODEL:
   Estructura de datos optimizada para la interfaz de usuario de Presentaciones.
   Mapea directamente con la entidad 'Presentacione' de la base de datos para 
   facilitar la visualización del catálogo en tablas y formularios.
*/