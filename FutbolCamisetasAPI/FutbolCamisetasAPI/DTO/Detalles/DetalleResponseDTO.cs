namespace FutbolCamisetasAPI.DTO.Detalles
{
    public class DetalleResponseDTO
    {
        public int IdDetalle { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnit { get; set; }
        public decimal Subtotal { get; set; }
        public string NombreCamiseta { get; set; } = string.Empty;
        public string NombreMarca { get; set; } = string.Empty;
        public string NombreTipo { get; set; } = string.Empty;
    }
}
