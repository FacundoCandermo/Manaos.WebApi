using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Identity.User
{
    public class CambiarPasswordRequestDto
    {
        [Required(ErrorMessage = "La contraseña nueva es obligatoria")]
        public string PasswordNueva { get; set; }
    }
}
