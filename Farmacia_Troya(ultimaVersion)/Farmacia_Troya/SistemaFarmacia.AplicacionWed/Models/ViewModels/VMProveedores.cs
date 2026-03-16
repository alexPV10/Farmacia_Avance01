namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMProveedores
    {
        public int IdProveedor { get; set; }

        public string? NombreProveedor { get; set; }

        public string? TelefonoProveedor { get; set; }

    }
}



/*
********************************************************************************************
Estructura de datos diseñada para la interfaz de usuario. Simplifica la entidad 
"Proveedore" para enviar solo el ID, nombre y telefono a la web, manteniendo la 
comunicacion ligera y protegiendo datos sensibles del servidor.

CONEXIONES CLAVE:
1. AutoMapper: Se utiliza para transformar este modelo en la entidad real "Proveedore".
2. ProveedoresController: Es el objeto que viaja en las peticiones AJAX del navegador.
********************************************************************************************
*/