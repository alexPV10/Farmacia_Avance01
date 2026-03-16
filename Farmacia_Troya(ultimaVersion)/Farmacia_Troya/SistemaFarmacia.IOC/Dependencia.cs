using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaFarmacia.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.DAL.Implementacion;
using SistemaFarmacia.BLL.Implementacion;
using SistemaFarmacia.BLL.Interfaces;
//using sistemaFarmacia.DAL.Implementacion;
using SistemaFarmacia.Entity;

namespace SistemaFarmacia.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration Configuration)
        {
            // 1. Configuración de la conexión a SQL Server
            services.AddDbContext<FarmaciaTroyaContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("CadenaSQL"));
            });

            // 2. Registro de Repositorios (Capa de Datos)
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<ICargoRepository, CargoRepository>();

            // 👇 NUEVO: Registrar repositorio de Cliente
            services.AddScoped<IClienteRepository, ClienteRepository>();

            // 3. Registro de Servicios (Capa de Negocio BLL)
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ICargoService, CargoService>();
            services.AddScoped<IUtilidadesService, UtilidadesServices>();
            services.AddScoped<IPresentacionService, PresentacionService>();
            services.AddScoped<IProveedorService, ProveedorService>();
            services.AddScoped<IMarcaService, MarcaService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<ICompraService, CompraService>();

            // 👇 NUEVO: Registrar servicio de Cliente
            services.AddScoped<IClienteService, ClienteService>();

            services.AddScoped<IVentaService, VentaService>();

            services.AddScoped<IGenericRepository<Negocio>, GenericRepository<Negocio>>();
            services.AddScoped<INegocioService, NegocioService>();

            // (Opcional) Limpiar registros duplicados si los hay
        }
    }
}

/*
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaFarmacia.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.DAL.Implementacion;
using SistemaFarmacia.BLL.Implementacion;
using SistemaFarmacia.BLL.Interfaces;
using sistemaFarmacia.DAL.Implementacion;

namespace SistemaFarmacia.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration Configuration)
        {
            // 1. Configuración de la conexión a SQL Server
            services.AddDbContext<FarmaciaTroyaContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("CadenaSQL"));
            });

            // 2. Registro de Repositorios (Capa de Datos)
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<ICargoRepository, CargoRepository>();

            // 3. Registro de Servicios (Capa de Negocio BLL)
            // Aquí se registra el servicio que causaba el error CS0103
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ICargoService, CargoService>();
            services.AddScoped<IUtilidadesService, UtilidadesServices>();
            services.AddScoped<IPresentacionService, PresentacionService>();
            services.AddScoped<IProveedorService, ProveedorService>();
            services.AddScoped<IMarcaService, MarcaService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<ICompraService, CompraService>();
            //services.AddScoped<IVentaService, VentaService>();
            // En el método InyectarDependencia, asegúrate de tener:
            //services.AddScoped<IVentaService, VentaService>();
            services.AddScoped<IProductoService, ProductoService>();

            // En el método InyectarDependencia
            services.AddScoped<IVentaService, VentaService>();
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        }
    }
}
*/
// Función: Centraliza el registro de todas las dependencias del proyecto para facilitar el mantenimiento.


/*
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaFarmacia.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using SistemaFarmacia.DAL.Interfaces;
using SistemaFarmacia.DAL.Implementacion;
using sistemaFarmacia.DAL.Implementacion;
using SistemaFarmacia.BLL.Implementacion;
using SistemaFarmacia.BLL.Interfaces;

namespace SistemaFarmacia.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration Configuration)
        {
            // 1. Contexto de Base de Datos
            services.AddDbContext<FarmaciaTroyaContext>(Options =>
            {
                Options.UseSqlServer(Configuration.GetConnectionString("CadenaSQL"));
            });

            // 2. Repositorios
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<ICargoRepository, CargoRepository>();

            // 3. Servicios BLL
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ICargoService, CargoService>();
            services.AddScoped<IUtilidadesService, UtilidadesServices>();
            services.AddScoped<IPresentacionService, PresentacionService>();
            services.AddScoped<IProveedorService, ProveedorService>();
            services.AddScoped<IMarcaService, MarcaService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<ICompraService, CompraService>();
            services.AddScoped<IVentaService, VentaService>();
        }
    }
}
*/
