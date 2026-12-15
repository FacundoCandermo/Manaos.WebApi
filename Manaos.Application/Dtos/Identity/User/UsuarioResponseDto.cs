namespace Manaos.Application.Dtos.Identity.User
{
    public class UsuarioResponseDto
    {
        public Guid Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string? FechaNacimiento { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
        public bool Bloqueado { get; set; }
    }
}
