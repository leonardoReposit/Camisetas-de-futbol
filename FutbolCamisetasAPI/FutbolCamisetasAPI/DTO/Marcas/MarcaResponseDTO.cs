namespace FutbolCamisetasAPI.DTO.Marcas
{
    public class MarcaResponseDTO
    {
        public int IdMarca { get; set; }
        public string NombreMarca { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public string? ImagenUrl { get; set; }
    }
}
