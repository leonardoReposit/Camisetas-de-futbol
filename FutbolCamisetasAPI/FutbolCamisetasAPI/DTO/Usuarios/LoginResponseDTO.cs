namespace FutbolCamisetasAPI.DTO.Usuarios
{
    public class LoginResponseDTO
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
