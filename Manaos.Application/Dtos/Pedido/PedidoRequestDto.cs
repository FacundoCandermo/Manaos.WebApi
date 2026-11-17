using Manaos.Enums;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Pedido
{
    public class PedidoRequestDto
    {
        //public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        [EnumDataType(typeof(EstadoPedido), ErrorMessage = "El estado no es válido")]
        public EstadoPedido Estado { get; set; }
        [Range(0, 999999999, ErrorMessage = "El total no puede ser negativo")]
        public decimal Total { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un cliente")]
        public int IdCliente { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una bodega de origen")]
        public int IdBodegaOrigen { get; set; }
    }
}
