
using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IMarcaRepository
    {
        Task<IEnumerable<Marca>> ListarAsync();
        Task<Marca?> ObtenerAsync(int id);
        Task<int> InsertarAsync(string nombreMarca, string? imagenUrl);
        Task<int> ActualizarAsync(int id, string nombreMarca, bool activo, string? imagenUrl);
        Task<int> EliminarAsync(int id);
    }
}