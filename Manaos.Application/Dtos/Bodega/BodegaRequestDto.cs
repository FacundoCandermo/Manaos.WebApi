using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.Bodega
{
    public class BodegaRequestDto
    {
        //public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 100 caracteres")]
        [DefaultValue("Bodega Central")]
        public string Nombre { get; set; }
        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres")]
        [DefaultValue("Av. Mitre 1200, Lobos")]
        public string? Direccion { get; set; }
        [DefaultValue(false)]
        public bool EsPrincipal { get; set; }
    }
}