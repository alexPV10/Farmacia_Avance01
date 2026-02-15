using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;
using Microsoft.EntityFrameworkCore;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IGenericRepository<Usuario> _usuarioRepositorio;
        private readonly IUtilidadesService _utilidadesService;

        public UsuarioService(IGenericRepository<Usuario> usuarioRepositorio, IUtilidadesService utilidadesService)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _utilidadesService = utilidadesService;
        }

        public async Task<Usuario> ValidarCrendenciales(string correo, string contrasena)
        {
            Usuario usuarioEncontrado = await _usuarioRepositorio.Obtener(u => u.Correo == correo, "IdCargoNavigation");
            if (usuarioEncontrado == null) return null;

            bool claveValida = _utilidadesService.VerificarClave(contrasena, usuarioEncontrado.Contrasena);
            return claveValida ? usuarioEncontrado : null;
        }

        public async Task<string> EncriptarClave(string contrasena) => _utilidadesService.EncriptarClave(contrasena);

        public async Task<Usuario> Crear(Usuario modelo)
        {
            // MEJORA: Guardar la clave plana para mostrarla al usuario
            string claveGenerada = _utilidadesService.GenerarClave();
            modelo.Contrasena = _utilidadesService.EncriptarClave(claveGenerada);

            // MEJORA: Crear una propiedad temporal para devolver la clave (no se guarda en BD)
            var usuarioCreado = await _usuarioRepositorio.Crear(modelo);

            // Usamos una propiedad no mapeada para devolver la clave (opcional)
            // Esto requeriría modificar la entidad Usuario para incluir [NotMapped]
            // Alternativa: crear un DTO específico para creación
            usuarioCreado.Contrasena = claveGenerada; // Temporal para mostrar al usuario

            return usuarioCreado;
        }

        public async Task<bool> CambiarContrasenaAsync(int idUsuario, string contrasenaActual, string nuevaContrasena)
        {
            Usuario usuario = await _usuarioRepositorio.Obtener(u => u.IdUsuario == idUsuario);
            if (usuario == null) return false;

            // Verifica si la clave que el usuario escribió es la misma que está en la BD
            if (!_utilidadesService.VerificarClave(contrasenaActual, usuario.Contrasena)) return false;

            usuario.Contrasena = _utilidadesService.EncriptarClave(nuevaContrasena);
            return await _usuarioRepositorio.Editar(usuario);
        }

        public async Task<List<Usuario>> Listar()
        {
            IQueryable<Usuario> query = await _usuarioRepositorio.Consultar();
            return await query.Include(u => u.IdCargoNavigation).ToListAsync();
        }

        public async Task<Usuario> ObtenerporId(int id)
        {
            return await _usuarioRepositorio.Obtener(u => u.IdUsuario == id, "IdCargoNavigation");
        }

        public async Task<bool> Editar(Usuario modelo) => await _usuarioRepositorio.Editar(modelo);

        public async Task<bool> Eliminar(int id)
        {
            Usuario usuario = await _usuarioRepositorio.Obtener(u => u.IdUsuario == id);
            return usuario != null && await _usuarioRepositorio.Eliminar(usuario);
        }
    }
}