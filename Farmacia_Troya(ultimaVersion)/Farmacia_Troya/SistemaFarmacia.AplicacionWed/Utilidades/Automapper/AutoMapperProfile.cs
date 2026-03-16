using AutoMapper;
using SistemaFarmacia.AplicacionWed.Models.ViewModels;
using SistemaFarmacia.BLL.Models;
using SistemaFarmacia.Entity;
using System.Globalization;

namespace SistemaFarmacia.AplicacionWed.Utilidades.AutoMapper
{
    // perfil de automapper que contiene todas las reglas de mapeo
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // mapeos para productos
            CreateMap<Producto, VMProducto>().ReverseMap();

            // mapea producto list dto a viewmodel para mostrar en tablas
            CreateMap<ProductoListaDto, VMProducto>()
                .ForMember(dest => dest.NombreMarca, opt => opt.MapFrom(src => src.NombreMarca))
                .ForMember(dest => dest.NombrePresentacion, opt => opt.MapFrom(src => src.NombrePresentacion))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
                .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad));

            // mapeos para compras

            // convierte compra list dto a viewmodel con formato de fechas
            CreateMap<CompraListaDto, VMCompra>()
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src =>
                    src.fechaVencimiento.HasValue ? src.fechaVencimiento.Value.ToString("yyyy-MM-dd") : ""))
                .ForMember(dest => dest.FechaHoraCompra, opt => opt.MapFrom(src =>
                    src.FechaHoraCompra.HasValue ? src.FechaHoraCompra.Value.ToString("yyyy-MM-dd HH:mm") : ""))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src =>
                    src.Precio > 0 ? src.Precio : src.TotalCompra));

            // convierte viewmodel a request dto para guardar compras
            CreateMap<VMCompra, CompraRequestDto>()
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.TotalCompra))
                .ForMember(dest => dest.PrecioVenta, opt => opt.MapFrom(src => src.Precio))
                .ForMember(dest => dest.fechaVencimiento, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.FechaVencimiento) ? (DateTime?)null :
                    DateTime.ParseExact(src.FechaVencimiento, "yyyy-MM-dd", CultureInfo.InvariantCulture)))
                .ReverseMap();

            // mapeo basico de compra a viewmodel con formato de fecha
            CreateMap<Compra, VMCompra>()
                .ForMember(dest => dest.FechaVencimiento, opt => opt.MapFrom(src =>
                    src.FechaVencimiento.HasValue ? src.FechaVencimiento.Value.ToString("yyyy-MM-dd") : ""))
                .ReverseMap();

            // mapeo de venta a request dto
            CreateMap<Venta, VentaRequestDto>()
                .ForMember(dest => dest.IdCliente, opt => opt.MapFrom(src => src.IdCliente))
                .ReverseMap();

            // mapeos para otras entidades
            CreateMap<Proveedore, VMProveedores>().ReverseMap();
            CreateMap<Marca, VMMarca>().ReverseMap();
            CreateMap<Presentacione, VMPresentacione>().ReverseMap();
            CreateMap<Usuario, VMUsuario>().ReverseMap();
            CreateMap<Cargo, VMcargo>().ReverseMap();
            CreateMap<Cliente, VMCliente>().ReverseMap();

            // mapeo para ventas (solo historial, no para crear)
            CreateMap<Venta, VentaRequestDto>().ReverseMap();
        }
    }
}