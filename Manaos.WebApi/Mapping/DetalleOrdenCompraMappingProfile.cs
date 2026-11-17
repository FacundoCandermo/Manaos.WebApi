using AutoMapper;
using Manaos.Application.Dtos.DetalleOrdenCompra;
using Manaos.Entities;

namespace Manaos.WebApi.Mapping
{
    public class DetalleOrdenCompraMappingProfile : Profile
    {
        public DetalleOrdenCompraMappingProfile()
        {
            CreateMap<DetalleOrdenCompra, DetalleOrdenCompraResponseDto>();
            // El subtotal lo calcula la entidad, no se toma del request
            CreateMap<DetalleOrdenCompraRequestDto, DetalleOrdenCompra>()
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
