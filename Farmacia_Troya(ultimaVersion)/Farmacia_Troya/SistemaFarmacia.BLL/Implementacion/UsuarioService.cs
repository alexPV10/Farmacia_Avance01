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

        // ⚡ MÉTODO CREAR CORREGIDO - VERSIÓN ORIGINAL QUE FUNCIONA

        public async Task<Usuario> Crear(Usuario modelo)
        {
            string contrasenaTemporal = _utilidadesService.GenerarClave();
            modelo.Contrasena = _utilidadesService.EncriptarClave(contrasenaTemporal);
            string contrasenaOriginal = contrasenaTemporal;

            var usuarioCreado = await _usuarioRepositorio.Crear(modelo);
            usuarioCreado.ContrasenaTemporal = contrasenaOriginal;

            Console.WriteLine($"[UsuarioService] Contraseña temporal generada: {contrasenaOriginal}");
            return usuarioCreado;
        }

        public async Task<bool> CambiarContrasenaAsync(int idUsuario, string contrasenaActual, string nuevaContrasena)
        {
            Usuario usuario = await _usuarioRepositorio.Obtener(u => u.IdUsuario == idUsuario);
            if (usuario == null) return false;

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

        public async Task<bool> Editar(Usuario modelo)
        {
            var usuarioExistente = await _usuarioRepositorio.Obtener(u => u.IdUsuario == modelo.IdUsuario);
            if (usuarioExistente == null) return false;

            usuarioExistente.NombreUsuario = modelo.NombreUsuario;
            usuarioExistente.ApellidoUsuario = modelo.ApellidoUsuario;
            usuarioExistente.Telefono = modelo.Telefono;
            usuarioExistente.Correo = modelo.Correo;
            usuarioExistente.IdCargo = modelo.IdCargo;
            usuarioExistente.FotoUrl = modelo.FotoUrl;

            return await _usuarioRepositorio.Editar(usuarioExistente);
        }

        public async Task<bool> Eliminar(int id)
        {
            Usuario usuario = await _usuarioRepositorio.Obtener(u => u.IdUsuario == id);
            return usuario != null && await _usuarioRepositorio.Eliminar(usuario);
        }

        public async Task<bool> ValidarContrasenaPorId(int idUsuario, string contrasenaIngresada)
        {
            try
            {
                var usuario = await _usuarioRepositorio.Obtener(u => u.IdUsuario == idUsuario);
                if (usuario == null) return false;

                return _utilidadesService.VerificarClave(contrasenaIngresada, usuario.Contrasena);
            }
            catch
            {
                return false;
            }
        }
    }
}