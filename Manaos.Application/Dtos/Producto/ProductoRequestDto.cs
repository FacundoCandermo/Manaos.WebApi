using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Producto
{
    public class ProductoRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres")]
        [DefaultValue("Manaos Cola 2.25L")]
        public string Nombre { get; set; }
        [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres")]
        [DefaultValue("Gaseosa sabor cola, botella retornable")]
        public string? Descripcion { get; set; }
        [Range(0, 999999999, ErrorMessage = "El precio no puede ser negativo")]
        [DefaultValue(1250.00)]
        public decimal Precio { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una categoría")]
        [DefaultValue(1)]
        public int IdCategoriaProducto { get; set; }
    }
}
