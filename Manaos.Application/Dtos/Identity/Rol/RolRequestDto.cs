using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Identity.Rol
{
    public class RolRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string Nombre { get; set; }
    }
}
