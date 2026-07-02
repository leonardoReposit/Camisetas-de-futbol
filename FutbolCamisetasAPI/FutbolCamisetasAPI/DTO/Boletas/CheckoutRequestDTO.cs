namespace FutbolCamisetasAPI.DTO.Boletas
{
    public class CheckoutItemDTO
    {
        public int IdCamiseta { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnit { get; set; }
    }

    public class CheckoutRequestDTO
    {
        public int IdUsuario { get; set; }
        public List<CheckoutItemDTO> Items { get; set; } = new();
    }
}
