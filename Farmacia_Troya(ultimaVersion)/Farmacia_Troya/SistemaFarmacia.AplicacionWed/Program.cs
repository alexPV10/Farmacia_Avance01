using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaFarmacia.AplicacionWed.Utilidades.AutoMapper;
using SistemaFarmacia.BLL.Implementacion;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.IOC;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios básicos de MVC
builder.Services.AddControllersWithViews();

// INVOCA LA CAPA IOC: Registra base de datos, repositorios y servicios BLL
builder.Services.InyectarDependencia(builder.Configuration);

// En Program.cs, agregar:
builder.Services.AddScoped<INegocioService, NegocioService>();

// Configuración de AutoMapper para mapeo de Entidades a DTOs
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// Configuración global de JSON: Transforma PascalCase de C# a camelCase para JavaScript
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// Seguridad: Configuración de Autenticación mediante Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option => {
        option.LoginPath = "/Acceso/Login";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        option.AccessDeniedPath = "/Home/Index";
    });

var app = builder.Build();

// Configuración del Middleware de ejecución
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Activar seguridad
app.UseAuthentication();
app.UseAuthorization();

// Ruta de inicio predeterminada
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Acceso}/{action=Login}/{id?}");

app.Run();
// Función: Inicializa la aplicación, activa los middlewares y define la ruta de arranque.

