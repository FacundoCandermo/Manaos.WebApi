using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Dtos.DetalleSolicitudReposicion
{
    public class DetalleSolicitudReposicionRequestDto
    {
        //public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una solicitud de reposición")]
        public int IdSolicitudReposicion { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto")]
        public int IdProducto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
    }
}
