using AutoMapper;
using Manaos.Application.Dtos.OrdenCompra;
using Manaos.Entities;

namespace Manaos.WebApi.Mapping
{
    public class OrdenCompraMappingProfile : Profile
    {
        public OrdenCompraMappingProfile()
        {
            CreateMap<OrdenCompra, OrdenCompraResponseDto>()
                .ForMember(dest => dest.Fecha, ori => ori.MapFrom(src => src.Fecha.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.Estado, ori => ori.MapFrom(src => src.Estado.ToString()));
            // El total no viene del request: lo recalcula DetallesOrdenesCompraController
            CreateMap<OrdenCompraRequestDto, OrdenCompra>()
                .ForMember(dest => dest.Total, opt => opt.Ignore());
        }
    }
}
