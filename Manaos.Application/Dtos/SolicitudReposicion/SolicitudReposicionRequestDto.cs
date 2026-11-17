using Manaos.Enums;
using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.SolicitudReposicion
{
    public class SolicitudReposicionRequestDto
    {
        //public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        [EnumDataType(typeof(EstadoSolicitudReposicion), ErrorMessage = "El estado no es válido")]
        public EstadoSolicitudReposicion Estado { get; set; }
        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres")]
        public string? Observaciones { get; set; }
    }
}
