
using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface ITipoRepository
    {
        Task<IEnumerable<Tipo>> ListarAsync();
        Task<Tipo?> ObtenerAsync(int id);
        Task<int> InsertarAsync(string nombreTipo);
        Task<int> ActualizarAsync(int id, string nombreTipo);
        Task<int> EliminarAsync(int id);
    }
}