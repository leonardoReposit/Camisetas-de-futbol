
using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IDetalleRepository
    {

        Task<IEnumerable<Detalle>> ListarAsync();
        Task<IEnumerable<Detalle>> ListarPorBoletaAsync(int idBoleta);
        Task<Detalle?> ObtenerAsync(int id);
        Task<int> InsertarAsync(int idBoleta, int idCamiseta, int cantidad, decimal precioUnit);
        Task<int> ActualizarAsync(int id, int cantidad, decimal precioUnit);
        Task<int> EliminarAsync(int id);
    }
}