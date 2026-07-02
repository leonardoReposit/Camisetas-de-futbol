using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IBoletaRepository
    {
        Task<IEnumerable<Boleta>> ListarAsync(int? idUsuario = null);
        Task<Boleta?> ObtenerAsync(int id);
        Task<int> InsertarAsync(int idUsuario, decimal total);
        Task<int> ActualizarAsync(int id, decimal total);
        Task<int> EliminarAsync(int id);
    }
}
