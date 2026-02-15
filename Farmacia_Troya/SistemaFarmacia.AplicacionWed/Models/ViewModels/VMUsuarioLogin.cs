namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMUsuarioLogin
    {
        public string Correo { get; set; }
        public string Clave { get; set; }
        public bool MantenerSesion { get; set; }
    }
}


/*
********************************************************************************************
Es un "objeto de transporte" (ViewModel). Su unica funcion es capturar los datos que 
el usuario escribe en el formulario de Login (correo, clave y el check de sesion) 
y llevarlos de forma segura hacia el controlador.

CONEXIONES CLAVE:
1. Login.cshtml (Vista): Los campos del formulario se vinculan con estas propiedades.
2. AccesoController (Web): Recibe esta clase como parametro para procesar el ingreso.
3. IUsuarioService (BLL): El controlador extrae el Correo y Clave de aqui para 
   enviarlos a validar al servicio.
********************************************************************************************
*/