namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMPresentacione
    {
        public int IdPresentacion { get; set; }

        public string? TipoPresentacion { get; set; }
    }
}



/*
********************************************************************************************
Es una version simplificada de la entidad real. Se usa para enviar y recibir datos 
desde la pagina web (HTML/JS) de forma segura, evitando exponer la estructura interna 
de la base de datos al navegador.

CONEXIONES CLAVE:
1. PresentacionesController: Es el objeto que el controlador recibe en los metodos POST y PUT.
2. AutoMapper: Se usa como molde para convertir estos datos a una Entidad real.
********************************************************************************************
*/