using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class MarcaService
    {
        private readonly IMarcaRepository _repository;

        public MarcaService(IMarcaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Marca>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Marca?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(string nombreMarca, string? imagenUrl)
        {
            if (string.IsNullOrWhiteSpace(nombreMarca))
                throw new ArgumentException("El nombre de la marca es obligatorio");

            return await _repository.InsertarAsync(nombreMarca, imagenUrl);
        }

        public async Task<int> ActualizarAsync(int id, string nombreMarca, bool activo, string? imagenUrl)
        {
            if (string.IsNullOrWhiteSpace(nombreMarca))
                throw new ArgumentException("El nombre de la marca es obligatorio");

            return await _repository.ActualizarAsync(id, nombreMarca, activo, imagenUrl);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}