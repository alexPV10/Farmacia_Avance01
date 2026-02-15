using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> ValidarCrendenciales(string correo, string contrasena);
        Task<string> EncriptarClave(string contrasena);
        Task<Usuario> Crear(Usuario modelo);
        Task<bool> CambiarContrasenaAsync(int idUsuario, string contrasenaActual, string nuevaContrasena);
        Task<List<Usuario>> Listar();
        Task<Usuario> ObtenerporId(int id);
        Task<bool> Editar(Usuario modelo);
        Task<bool> Eliminar(int id);
    }
}



/*
********************************************************************************************
Define que operaciones se pueden realizar (Login, Encriptado, CRUD) sin detallar el codigo interno, 
asegurando que el Controlador y el Servicio hablen el mismo idioma.

CONEXIONES CLAVE:
1. UsuarioService.cs (BLL): Es quien cumple y programa estas funciones.
2. Acceso/UsuarioControllers (Web): Usan esta interfaz para pedir acciones al sistema.
3. Usuario.cs (Entity): Es el objeto principal que fluye a traves de estos metodos.
4. Dependencia.cs (IOC): Vincula esta interfaz con su implementacion real para que 
   el proyecto funcione.
********************************************************************************************
*/