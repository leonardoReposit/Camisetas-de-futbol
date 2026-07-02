
using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface ICamisetasRepository
    {

        Task<IEnumerable<Camiseta>> ListarAsync();
        Task<Camiseta?> ObtenerAsync(int id);
        Task<int> InsertarAsync(int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl);
        Task<int> ActualizarAsync(int id, int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl, bool activo);
        Task<int> EliminarAsync(int id);
        Task<int> DescontarStockAsync(int id, int cantidad);
    }
}