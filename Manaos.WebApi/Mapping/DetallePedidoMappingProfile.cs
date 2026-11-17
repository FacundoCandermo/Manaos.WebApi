using AutoMapper;
using Manaos.Application.Dtos.DetallePedido;
using Manaos.Entities;

namespace Manaos.WebApi.Mapping
{
    public class DetallePedidoMappingProfile : Profile
    {
        public DetallePedidoMappingProfile()
        {
            CreateMap<DetallePedido, DetallePedidoResponseDto>();
            // El subtotal lo calcula la entidad, no se toma del request
            CreateMap<DetallePedidoRequestDto, DetallePedido>()
                .ForMember(dest => dest.Subtotal, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.SetCantidad(src.Cantidad);
                    dest.SetPrecioUnitario(src.PrecioUnitario);
                    dest.SetSubtotal();
                });
        }
    }
}
