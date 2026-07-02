namespace FutbolCamisetasAPI.DTO.Marcas
{
    public class MarcaRequestDTO
    {
        public string NombreMarca { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public string? ImagenUrl { get; set; }
    }
}
