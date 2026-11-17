using Manaos.Enums;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.OrdenCompra
{
    public class OrdenCompraRequestDto
    {
        //public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        [EnumDataType(typeof(EstadoOrdenCompra), ErrorMessage = "El estado no es válido")]
        public EstadoOrdenCompra Estado { get; set; }
        // El total lo calcula la API a partir de los renglones
        //public decimal Total { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un proveedor")]
        public int IdProveedor { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una bodega de destino")]
        public int IdBodegaDestino { get; set; }
    }
}
