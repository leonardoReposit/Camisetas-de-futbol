namespace FutbolCamisetasAPI.DTO.Camisetas
{
    public class CamisetaRequestDTO
    {
        public int IdEquipo { get; set; }
        public int IdMarca { get; set; }
        public int IdTipo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Talla { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImagenUrl { get; set; }
        public bool Activo { get; set; } = true;
    }
}
