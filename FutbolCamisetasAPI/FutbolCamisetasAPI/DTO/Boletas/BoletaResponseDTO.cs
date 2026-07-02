namespace FutbolCamisetasAPI.DTO.Boletas
{
    public class BoletaResponseDTO
    {
        public int IdBoleta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string EmailUsuario { get; set; } = string.Empty;
    }
}
