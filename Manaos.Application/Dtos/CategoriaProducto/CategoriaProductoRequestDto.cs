using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.CategoriaProducto
{
    public class CategoriaProductoRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 50 caracteres")]
        [DefaultValue("Gaseosas")]
        public string Nombre { get; set; }
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres")]
        [DefaultValue("Bebidas con gas, varias variedades")]
        public string? Descripcion { get; set; }
    }
}
