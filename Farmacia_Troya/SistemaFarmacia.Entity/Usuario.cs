using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? NombreUsuario { get; set; }

    public string? ApellidoUsuario { get; set; }

    public string? Contrasena { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public int? IdCargo { get; set; }

    // Esta es la nueva propiedad para la url de la foto
    public string? FotoUrl { get; set; }

    public virtual Cargo? IdCargoNavigation { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}



/*
********************************************************************************************
Representa la tabla "Usuario" de SQL Server en el codigo. Es el modelo base que contiene 
toda la informacion real almacenada, incluyendo la relacion con Cargos y Ventas.

CONEXIONES CLAVE:
1. Base de Datos: Mapea directamente con las columnas de la tabla Usuario.
2. FarmaciaTroyaContext (DAL): Es utilizado por el DBContext para realizar consultas.
3. IUsuarioService (BLL): Es el objeto que el servicio busca, crea o edita.
4. AccesoController (Web): De aqui se extraen los datos para crear la sesion (Claims).
********************************************************************************************
*/