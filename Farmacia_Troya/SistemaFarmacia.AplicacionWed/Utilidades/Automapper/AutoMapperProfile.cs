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
            // MAPEOS PARA COMPRAS
            // ============================================================
            CreateMap<VMCompra, CompraRequestDto>().ReverseMap();

            CreateMap<Compra, VMCompra>()
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src =>
                    src.FechaVencimiento.HasValue ? src.FechaVencimiento.Value.ToString("yyyy-MM-dd") : ""))
                .ReverseMap();

            // ============================================================
            // MAPEOS PARA PRODUCTOS
            // ============================================================

            // 1. Mapeo directo de la Entidad (Para Crear/Editar)
            CreateMap<Producto, VMProducto>().ReverseMap();

            // 2. Mapeo desde el DTO de Lista (Para la tabla principal)
            // NOTA: Se eliminó el punto y coma intermedio y el ReverseMap va al final o solo si es necesario.
            CreateMap<ProductoListaDto, VMProducto>()
                .ForMember(dest => dest.NombreMarca, opt => opt.MapFrom(src => src.NombreMarca))
                .ForMember(dest => dest.NombrePresentacion, opt => opt.MapFrom(src => src.NombrePresentacion))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
                .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad));

            // ============================================================
            // OTROS MAPEOS
            // ============================================================
            CreateMap<Proveedore, VMProveedores>().ReverseMap();
            CreateMap<Marca, VMMarca>().ReverseMap();
            CreateMap<Presentacione, VMPresentacione>().ReverseMap();
            CreateMap<Usuario, VMUsuario>().ReverseMap();
        }
    }
}