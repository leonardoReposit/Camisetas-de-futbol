using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class TipoService
    {
        private readonly ITipoRepository _repository;

        public TipoService(ITipoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Tipo>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Tipo?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(string nombreTipo)
        {
            if (string.IsNullOrWhiteSpace(nombreTipo))
                throw new ArgumentException("El nombre del tipo es obligatorio");

            // Validar que sea un tipo válido (LOCAL, VISITA, ENTRENAMIENTO)
            var tiposValidos = new[] { "LOCAL", "VISITA", "ENTRENAMIENTO" };
            if (!tiposValidos.Contains(nombreTipo.ToUpper()))
                throw new ArgumentException("El tipo debe ser LOCAL, VISITA o ENTRENAMIENTO");

            return await _repository.InsertarAsync(nombreTipo.ToUpper());
        }

        public async Task<int> ActualizarAsync(int id, string nombreTipo)
        {
            if (string.IsNullOrWhiteSpace(nombreTipo))
                throw new ArgumentException("El nombre del tipo es obligatorio");

            var tiposValidos = new[] { "LOCAL", "VISITA", "ENTRENAMIENTO" };
            if (!tiposValidos.Contains(nombreTipo.ToUpper()))
                throw new ArgumentException("El tipo debe ser LOCAL, VISITA o ENTRENAMIENTO");

            return await _repository.ActualizarAsync(id, nombreTipo.ToUpper());
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}