using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Manaos.Application.Validaciones;

namespace Manaos.Application.Dtos.Cliente
{
    public class ClienteRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres")]
        [DefaultValue("Kiosco El Centro")]
        public string Nombre { get; set; }
        [NoVacio(ErrorMessage = "El CUIT no puede enviarse vacío. Si no se tiene, el campo tiene que ir en null")]
        [RegularExpression(@"^.{13}$", ErrorMessage = "El CUIT debe tener 13 caracteres (ej. 20-12345678-9)")]
        [DefaultValue("20-12345678-9")]
        public string? Cuit { get; set; }
        [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres")]
        [DefaultValue("2227-555123")]
        public string? Telefono { get; set; }
        [NoVacio(ErrorMessage = "El email no puede enviarse vacío. Si no se tiene, el campo tiene que ir en null")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "El email no es válido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        [DefaultValue("contacto@kioscocentro.com.ar")]
        public string? Email { get; set; }
        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres")]
        [DefaultValue("San Martín 450, Lobos")]
        public string? Direccion { get; set; }
    }
}
