namespace SistemaFarmacia.AplicacionWed.Utilidades.Response
{
    public class GenericResponse<TObjenct>
    {
        public bool Estado {  get; set; }

        public string? Mensaje { get; set; }

        public TObjenct? objeto { get; set; }

        public List<TObjenct>? ListaObjeto { get; set; }

    }
}



/*
********************************************************************************************
Clase generica que estandariza las respuestas del servidor hacia el frontend (JavaScript). 
Asegura que todas las peticiones devuelvan siempre el mismo formato: un estado (exito/error), 
un mensaje explicativo y el objeto o lista de datos resultante.

CONEXIONES CLAVE:
1. Controladores: Lo usan para envolver sus resultados antes de enviarlos.
2. JavaScript (Vistas): Recibe este objeto y lee la propiedad "estado" para mostrar alertas.
********************************************************************************************
*/