using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaFarmacia.AplicacionWed.Utilidades.AutoMapper;
using SistemaFarmacia.IOC; // Aquí es donde reside la magia de tus dependencias
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Controladores y Vistas
builder.Services.AddControllersWithViews();

// 2. Inyección de Dependencias (Capa IOC)
// Esta línea llama a todas tus clases de servicio (Producto, Compra, Usuario, etc.)
builder.Services.InyectarDependencia(builder.Configuration);

// 3. Configuración de Automapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// 4. Configuración de JSON (CamelCase para compatibilidad con JavaScript/DataTables)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// 5. Configuración de Autenticación por Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option => {
        option.LoginPath = "/Acceso/Login";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        option.AccessDeniedPath = "/Home/Index";
    });

var app = builder.Build();

// Configuración del Pipeline de HTTP (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Acceso}/{action=Login}/{id?}");

app.Run();

/*using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaFarmacia.AplicacionWed.Utilidades.AutoMapper; // Corregido: M mayúscula
using SistemaFarmacia.BLL.Implementacion;
using SistemaFarmacia.BLL.Interfaces;
using SistemaFarmacia.IOC;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Controladores y Vistas
builder.Services.AddControllersWithViews();

// 2. Inyección de Dependencias (Tu capa IOC)
builder.Services.InyectarDependencia(builder.Configuration);

// 3. Configuración de Automapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// 4. Configuración de JSON (CamelCase para DataTables)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// 5. CONFIGURACIÓN DE AUTENTICACIÓN POR COOKIES
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option => {
        option.LoginPath = "/Acceso/Login";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        option.AccessDeniedPath = "/Home/Index";
    });

builder.Services.AddScoped<IVentaService, VentaService>();

var app = builder.Build();

// Configuración del Pipeline de HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Acceso}/{action=Login}/{id?}");

app.Run();
*/