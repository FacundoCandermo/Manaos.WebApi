using AutoMapper;
using Manaos.Application.Dtos.Pedido;
using Manaos.Entities;

namespace Manaos.WebApi.Mapping
{
    public class PedidoMappingProfile : Profile
    {
        public PedidoMappingProfile()
        {
            CreateMap<Pedido, PedidoResponseDto>()
                .ForMember(dest => dest.Fecha, ori => ori.MapFrom(src => src.Fecha.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.Estado, ori => ori.MapFrom(src => src.Estado.ToString()));
            // El total no viene del request: lo recalcula DetallesPedidosController
            CreateMap<PedidoRequestDto, Pedido>()
                .ForMember(dest => dest.Total, opt => opt.Ignore());
        }
    }
}
