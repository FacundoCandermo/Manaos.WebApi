using Manaos.Enums;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.MovimientoStock
{
    public class MovimientoStockRequestDto
    {
        //public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto")]
        public int IdProducto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una bodega")]
        public int IdBodega { get; set; }
        // Obligatoria solo cuando el tipo es Transferencia
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una bodega de destino")]
        public int? IdBodegaDestino { get; set; }
        [EnumDataType(typeof(TipoMovimientoStock), ErrorMessage = "El tipo de movimiento no es válido")]
        public TipoMovimientoStock Tipo { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        [StringLength(300, ErrorMessage = "Las observaciones no pueden superar los 300 caracteres")]
        public string? Observaciones { get; set; }
    }
}
