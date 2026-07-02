using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class EquiposService
    {
        private readonly IEquipoRepository _repository;

        public EquiposService(IEquipoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Models.Equipo>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Models.Equipo?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(string nombreEquipo, string? imagenUrl)
        {
            if (string.IsNullOrWhiteSpace(nombreEquipo))
                throw new ArgumentException("El nombre del equipo es obligatorio");

            return await _repository.InsertarAsync(nombreEquipo.Trim(), imagenUrl);
        }

        public async Task<int> ActualizarAsync(int id, string nombreEquipo, string? imagenUrl, bool activo)
        {
            if (string.IsNullOrWhiteSpace(nombreEquipo))
                throw new ArgumentException("El nombre del equipo es obligatorio");

            return await _repository.ActualizarAsync(id, nombreEquipo.Trim(), imagenUrl, activo);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}
