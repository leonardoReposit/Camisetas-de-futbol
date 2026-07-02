using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IEquipoRepository
    {
        Task<IEnumerable<Equipo>> ListarAsync();
        Task<Equipo?> ObtenerAsync(int id);
        Task<int> InsertarAsync(string nombreEquipo, string? imagenUrl);
        Task<int> ActualizarAsync(int id, string nombreEquipo, string? imagenUrl, bool activo);
        Task<int> EliminarAsync(int id);
    }
}
