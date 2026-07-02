namespace FutbolCamisetasAPI.Models
{
    public class Detalle
    {
        public int IdDetalle { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnit { get; set; }
        public decimal Subtotal { get; set; }
        public int IdBoleta { get; set; }
        public int IdCamiseta { get; set; }
        public string? NombreCamiseta { get; set; }
        public string? NombreMarca { get; set; }
        public string? NombreTipo { get; set; }
    }
}
