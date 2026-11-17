using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.StockBodega
{
    public class StockBodegaRequestDto
    {
        //public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto")]
        public int IdProducto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una bodega")]
        public int IdBodega { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa")]
        public int Cantidad { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo")]
        public int StockMinimo { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "El stock máximo no puede ser negativo")]
        public int StockMaximo { get; set; }
    }
}
