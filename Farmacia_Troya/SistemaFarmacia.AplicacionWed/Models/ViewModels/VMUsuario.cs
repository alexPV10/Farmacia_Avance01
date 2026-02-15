using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMUsuario
    {
        public int IdUsuario { get; set; }

        public string? NombreUsuario { get; set; }

        public string? ApellidoUsuario { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public int? IdCargo { get; set; }

        public string? NombreCargo { get; set; }

        public string? Contrasena { get; set; }

        // Nueva propiedad para la URL de la foto
        public string? FotoUrl { get; set; }

    }
}


/*
********************************************************************************************
Es el contenedor de datos que se usa en la pantalla de "Gestion de Usuarios". 
A diferencia de la base de datos, este modelo incluye el "NombreCargo" (texto) 
y una "FotoUrl" para que el sistema pueda mostrar la imagen del empleado y 
su puesto de trabajo en la interfaz.

CONEXIONES CLAVE:
1. UsuarioController: Recibe este objeto cuando se crea o edita un empleado.
2. Formulario Perfil: Se usa para que el usuario cambie su correo, telefono o foto.
3. AutoMapper: Convierte este modelo a la entidad real "Usuario" para guardarlo.
********************************************************************************************
*/