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
   Define la estructura de datos necesaria para el inicio de sesión. 
   Captura las credenciales del usuario (correo y contraseña) y transporta 
   la preferencia de persistencia de sesión (cookie) desde el formulario 
   hacia el controlador de acceso.
*/