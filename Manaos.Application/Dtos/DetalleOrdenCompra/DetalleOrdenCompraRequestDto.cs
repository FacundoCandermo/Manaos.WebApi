using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.DetalleOrdenCompra
{
    public class DetalleOrdenCompraRequestDto
    {
        //public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una orden de compra")]
        public int IdOrdenCompra { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto")]
        public int IdProducto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
        [Range(0, 999999999, ErrorMessage = "El precio unitario no puede ser negativo")]
        public decimal PrecioUnitario { get; set; }
        [Range(0, 999999999, ErrorMessage = "El subtotal no puede ser negativo")]
        public decimal Subtotal { get; set; }
    }
}
