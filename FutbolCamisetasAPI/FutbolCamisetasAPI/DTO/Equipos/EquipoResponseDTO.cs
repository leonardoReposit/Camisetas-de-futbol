namespace FutbolCamisetasAPI.DTO.Equipos
{
    public class EquipoResponseDTO
    {
        public int IdEquipo { get; set; }
        public string NombreEquipo { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public bool Activo { get; set; }
    }
}
