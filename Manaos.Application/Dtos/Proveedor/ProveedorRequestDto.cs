using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Manaos.Application.Validaciones;

namespace Manaos.Application.Dtos.Proveedor
{
    public class ProveedorRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres")]
        [DefaultValue("Manaos Fábrica Central")]
        public string Nombre { get; set; }
        [NoVacio(ErrorMessage = "El CUIT no puede enviarse vacío. Si no se tiene, el campo tiene que ir en null")]
        [RegularExpression(@"^.{13}$", ErrorMessage = "El CUIT debe tener 13 caracteres (ej. 30-99887766-5)")]
        [DefaultValue("30-99887766-5")]
        public string? Cuit { get; set; }
        [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres")]
        [DefaultValue("011-4555-7800")]
        public string? Telefono { get; set; }
        [NoVacio(ErrorMessage = "El email no puede enviarse vacío. Si no se tiene, el campo tiene que ir en null")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "El email no es válido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        [DefaultValue("ventas@manaos.com.ar")]
        public string? Email { get; set; }
        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres")]
        [DefaultValue("Ruta 3 Km 45, Cañuelas")]
        public string? Direccion { get; set; }
    }
}
