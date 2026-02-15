using AutoMapper;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;
using System.Globalization;

namespace SistemaFarmacia.AplicacionWed.Utilidades.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ============================================================
            // 1. MAPEOS PARA PRODUCTOS
            // ============================================================

            // Entidad <-> ViewModel (Para Crear/Editar)
            CreateMap<Producto, VMProducto>().ReverseMap();

            // DTO de Lista -> ViewModel (Para mostrar en tablas con nombres de marca/presentación)
            CreateMap<ProductoListaDto, VMProducto>()
                .ForMember(dest => dest.NombreMarca, opt => opt.MapFrom(src => src.NombreMarca))
                .ForMember(dest => dest.NombrePresentacion, opt => opt.MapFrom(src => src.NombrePresentacion))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
                .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad));

            // ============================================================
            // 2. MAPEOS PARA COMPRAS
            // ============================================================

            // Listado Detallado (CompraListaDto -> VMCompra)
            CreateMap<CompraListaDto, VMCompra>()
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src =>
                    src.fechaVencimiento.HasValue ? src.fechaVencimiento.Value.ToString("yyyy-MM-dd") : ""))
                .ForMember(dest => dest.FechaHoraCompra, opt => opt.MapFrom(src =>
                    src.FechaHoraCompra.HasValue ? src.FechaHoraCompra.Value.ToString("yyyy-MM-dd HH:mm") : ""))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src =>
                    src.Precio > 0 ? src.Precio : src.TotalCompra));

            // Guardar / Editar (VM -> DTO Request)
            CreateMap<VMCompra, CompraRequestDto>()
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.TotalCompra))
                .ForMember(dest => dest.PrecioVenta, opt => opt.MapFrom(src => src.Precio))
                .ForMember(dest => dest.fechaVencimiento, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.FechaVencimiento) ? (DateTime?)null :
                    DateTime.ParseExact(src.FechaVencimiento, "yyyy-MM-dd", CultureInfo.InvariantCulture)))
                .ReverseMap();

            // Entidad <-> ViewModel
            CreateMap<Compra, VMCompra>()
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src =>
                    src.FechaVencimiento.HasValue ? src.FechaVencimiento.Value.ToString("yyyy-MM-dd") : ""))
                .ReverseMap();

            // ============================================================
            // 3. OTROS MAPEOS (Proveedores, Marcas, Usuarios, etc.)
            // ============================================================
            CreateMap<Proveedore, VMProveedores>().ReverseMap();
            CreateMap<Marca, VMMarca>().ReverseMap();
            CreateMap<Presentacione, VMPresentacione>().ReverseMap();
            CreateMap<Usuario, VMUsuario>().ReverseMap();
            CreateMap<Cargo, VMcargo>().ReverseMap();

            // ============================================================
            // 4. MAPEO PARA VENTAS (SOLO PARA HISTORIAL - NO PARA CREAR)
            // ============================================================
            // Solo mantenemos este para historial si es necesario
            CreateMap<Venta, VentaRequestDto>().ReverseMap();

            // ¡NO USAR AUTOMAPPER PARA CREAR VENTAS! Se hace manualmente
            // Elimina los mapeos de DetalleVentaRequest y VentaRequestDto->Venta
        }
    }
}





/*
********************************************************************************************
RESUMEN DE FUNCIONAMIENTO - AUTOMAPPER PROFILE

DESCRIPCION:
Centraliza todas las reglas de conversion de datos del sistema. Permite transformar 
Entidades (SQL) a ViewModels (Vista) y viceversa, gestionando formatos de fecha 
especificos y calculos de precios de forma automatica para evitar codigo repetido.

CONEXIONES CLAVE:
1. Entidades (Entity): Origen de los datos reales de la base de datos.
2. ViewModels & DTOs: Destinos formateados para la interfaz o logica de negocio.
3. Program.cs: Se registra al inicio de la app para estar disponible en todo el proyecto.
********************************************************************************************
*/




