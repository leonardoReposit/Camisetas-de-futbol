// ═══════════════════════════════════════════════════════════════════
// ARCHIVO: Repositories/IRolRepository.cs
// ═══════════════════════════════════════════════════════════════════
using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IRolRepository
    {
        Task<IEnumerable<Rol>> ListarAsync();
        Task<Rol?> ObtenerAsync(int id);
        Task<int> InsertarAsync(string nombreRol);
        Task<int> ActualizarAsync(int id, string nombreRol);
        Task<int> EliminarAsync(int id);
    }
}