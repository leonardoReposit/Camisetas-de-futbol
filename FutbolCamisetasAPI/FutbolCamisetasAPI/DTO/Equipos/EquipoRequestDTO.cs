namespace FutbolCamisetasAPI.DTO.Equipos
{
    public class EquipoRequestDTO
    {
        public string NombreEquipo { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public bool Activo { get; set; } = true;
    }
}
