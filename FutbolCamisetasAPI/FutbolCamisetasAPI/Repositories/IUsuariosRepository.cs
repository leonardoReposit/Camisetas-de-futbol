using FutbolCamisetasAPI.Models;

namespace FutbolCamisetasAPI.Repositories
{
    public interface IUsuariosRepository
    {
        Task<IEnumerable<Usuario>> ListarAsync();
        Task<Usuario?> ObtenerAsync(int id);
        Task<int> InsertarAsync(int idRol, string nombre, string email, string password);
        Task<int> ActualizarAsync(int idUsuario, int idRol, string nombre, string email);
        Task<int> EliminarAsync(int idUsuario);
        Task<Usuario?> ObtenerPorEmailAsync(string email);
        Task<int> ActualizarPasswordAsync(int idUsuario, string password);
    }
}
