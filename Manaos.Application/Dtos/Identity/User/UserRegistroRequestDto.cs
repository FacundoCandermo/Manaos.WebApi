using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Identity.User
{
    public class UserRegistroRequestDto
    {
        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Los nombres deben tener entre 1 y 100 caracteres")]
        public string Nombres { get; set; }
        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Los apellidos deben tener entre 1 y 100 caracteres")]
        public string Apellidos { get; set; }
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        [StringLength(256, ErrorMessage = "El email no puede superar los 256 caracteres")]
        public string Email { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaNacimiento { get; set; }
    }
}
