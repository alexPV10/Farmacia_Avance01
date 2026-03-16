using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.BLL.Implementacion
{
    public class NegocioService : INegocioService
    {
        // repositorio para acceder a los datos del negocio
        private readonly IGenericRepository<Negocio> _negocioRepository;
        // repositorio para acceder a los datos de usuarios
        private readonly IGenericRepository<Usuario> _usuarioRepository;

        public NegocioService(
            IGenericRepository<Negocio> negocioRepository,
            IGenericRepository<Usuario> usuarioRepository)
        {
            _negocioRepository = negocioRepository;
            _usuarioRepository = usuarioRepository;
        }

        // obtiene los datos del negocio, si no existe devuelve uno vacio con valores por defecto
        public async Task<NegocioDto> Obtener()
        {
            try
            {
                // consulta todos los negocios (normalmente solo hay uno)
                var query = await _negocioRepository.Consultar();
                var negociosList = await query.ToListAsync();
                var negocio = negociosList.FirstOrDefault();

                // si no hay negocio registrado, devuelve uno vacio con impuesto por defecto
                if (negocio == null)
                {
                    return new NegocioDto
                    {
                        IdNegocio = 0,
                        NombreComercial = "",
                        RazonSocial = "",
                        Nit = "",
                        Nrc = "",
                        Correo = "",
                        Telefono = "",
                        Direccion = "",
                        Giro = "",
                        Impuesto = 13,
                        FechaActualizacion = null,
                        NombreActualizadoPor = ""
                    };
                }

                // convierte la entidad a dto para enviar al frontend
                return new NegocioDto
                {
                    IdNegocio = negocio.IdNegocio,
                    NombreComercial = negocio.NombreComercial ?? "",
                    RazonSocial = negocio.RazonSocial ?? "",
                    Nit = negocio.Nit ?? "",
                    Nrc = negocio.Nrc ?? "",
                    Correo = negocio.Correo ?? "",
                    Telefono = negocio.Telefono ?? "",
                    Direccion = negocio.Direccion ?? "",
                    Giro = negocio.Giro ?? "",
                    Impuesto = negocio.Impuesto,
                    FechaActualizacion = negocio.FechaActualizacion,
                    // el nombre del usuario ya esta guardado directamente en actualizado por
                    NombreActualizadoPor = negocio.ActualizadoPor ?? ""
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener datos del negocio: {ex.Message}");
            }
        }

        // guarda o actualiza los datos del negocio, solo para administradores
        public async Task<NegocioResponseDto> Guardar(NegocioDto modelo, int idUsuario)
        {
            try
            {
                // busca el usuario que esta haciendo la modificacion
                var usuarioQuery = await _usuarioRepository.Consultar();
                var usuario = await usuarioQuery
                    .Include(u => u.IdCargoNavigation)
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                // valida que el usuario exista
                if (usuario == null)
                {
                    return new NegocioResponseDto
                    {
                        Estado = false,
                        Mensaje = "Usuario no encontrado"
                    };
                }

                // verifica que sea administrador (idcargo = 1)
                if (usuario.IdCargo != 1)
                {
                    return new NegocioResponseDto
                    {
                        Estado = false,
                        Mensaje = "Solo los administradores pueden modificar los datos del negocio"
                    };
                }

                // busca si ya existe un registro de negocio
                var query = await _negocioRepository.Consultar();
                var negociosList = await query.ToListAsync();
                var negocio = negociosList.FirstOrDefault();

                // prepara el nombre completo del usuario para guardarlo
                string nombreUsuario = $"{usuario.NombreUsuario} {usuario.ApellidoUsuario}".Trim();

                // si no hay negocio, crea uno nuevo
                if (negocio == null)
                {
                    negocio = new Negocio
                    {
                        NombreComercial = modelo.NombreComercial,
                        RazonSocial = modelo.RazonSocial,
                        Nit = modelo.Nit,
                        Nrc = modelo.Nrc,
                        Correo = modelo.Correo,
                        Telefono = modelo.Telefono,
                        Direccion = modelo.Direccion,
                        Giro = modelo.Giro,
                        Impuesto = modelo.Impuesto,
                        FechaActualizacion = DateTime.Now,
                        ActualizadoPor = nombreUsuario
                    };

                    await _negocioRepository.Crear(negocio);
                }
                else
                {
                    // si ya existe, actualiza el registro existente
                    negocio.NombreComercial = modelo.NombreComercial;
                    negocio.RazonSocial = modelo.RazonSocial;
                    negocio.Nit = modelo.Nit;
                    negocio.Nrc = modelo.Nrc;
                    negocio.Correo = modelo.Correo;
                    negocio.Telefono = modelo.Telefono;
                    negocio.Direccion = modelo.Direccion;
                    negocio.Giro = modelo.Giro;
                    negocio.Impuesto = modelo.Impuesto;
                    negocio.FechaActualizacion = DateTime.Now;
                    negocio.ActualizadoPor = nombreUsuario;

                    await _negocioRepository.Editar(negocio);
                }

                // actualiza el dto con los datos guardados para devolverlo
                modelo.IdNegocio = negocio.IdNegocio;
                modelo.FechaActualizacion = negocio.FechaActualizacion;
                modelo.NombreActualizadoPor = nombreUsuario;

                // devuelve respuesta exitosa
                return new NegocioResponseDto
                {
                    Estado = true,
                    Mensaje = "Datos guardados correctamente",
                    Objeto = modelo
                };
            }
            catch (Exception ex)
            {
                // si hay error, devuelve respuesta con el mensaje
                return new NegocioResponseDto
                {
                    Estado = false,
                    Mensaje = $"Error al guardar: {ex.Message}"
                };
            }
        }
    }
}