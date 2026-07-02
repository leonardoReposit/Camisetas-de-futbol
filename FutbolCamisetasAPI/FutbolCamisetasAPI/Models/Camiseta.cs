namespace FutbolCamisetasAPI.Models
{
    public class Camiseta
    {
        public int IdCamiseta { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Talla { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; }
        public string? ImagenUrl { get; set; }
        public int IdEquipo { get; set; }
        public int IdMarca { get; set; }
        public int IdTipo { get; set; }
        public string? NombreEquipo { get; set; }
        public string? NombreMarca { get; set; }
        public string? NombreTipo { get; set; }
    }
}
