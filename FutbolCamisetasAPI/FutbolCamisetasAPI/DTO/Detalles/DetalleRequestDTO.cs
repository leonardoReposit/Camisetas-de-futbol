namespace FutbolCamisetasAPI.DTO.Detalles
{
    public class DetalleRequestDTO
    {
        public int IdBoleta { get; set; }
        public int IdCamiseta { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnit { get; set; }
    }
}
