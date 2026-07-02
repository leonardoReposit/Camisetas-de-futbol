namespace FutbolCamisetasAPI.DTO.Usuarios
{
    public class UsuarioRequestDTO
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
