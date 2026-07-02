namespace FutbolCamisetasAPI.Models
{
    public class Boleta
    {
        public int IdBoleta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public int IdUsuario { get; set; }
        public string? NombreUsuario { get; set; }
        public string? EmailUsuario { get; set; }
    }
}
