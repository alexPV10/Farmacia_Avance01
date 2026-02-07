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