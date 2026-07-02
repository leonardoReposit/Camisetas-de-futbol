using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public interface IRolService
    {
        Task<IEnumerable<Rol>> ListarAsync();
        Task<Rol?> ObtenerAsync(int id);
        Task<int> InsertarAsync(string nombreRol);
        Task<int> ActualizarAsync(int id, string nombreRol);
        Task<int> EliminarAsync(int id);
    }

    public class RolService : IRolService
    {
        private readonly IRolRepository _repository;

        public RolService(IRolRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Rol>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Rol?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new ArgumentException("El nombre del rol no puede estar vacío");

            return await _repository.InsertarAsync(nombreRol);
        }

        public async Task<int> ActualizarAsync(int id, string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new ArgumentException("El nombre del rol no puede estar vacío");

            return await _repository.ActualizarAsync(id, nombreRol);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}