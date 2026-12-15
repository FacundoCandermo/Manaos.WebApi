using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Identity.User
{
    public class UsuarioRequestDto
    {
        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(100, ErrorMessage = "Los nombres no pueden superar los 100 caracteres")]
        public string Nombres { get; set; }
        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden superar los 100 caracteres")]
        public string Apellidos { get; set; }
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        public string Email { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaNacimiento { get; set; }
        // Obligatoria solo al crear
        public string? Password { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
