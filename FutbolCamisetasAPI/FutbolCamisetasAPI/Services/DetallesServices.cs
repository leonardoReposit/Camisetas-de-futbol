using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class DetallesService
    {
        private readonly IDetalleRepository _repository;

        public DetallesService(IDetalleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Detalle>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<IEnumerable<Detalle>> ListarPorBoletaAsync(int idBoleta)
        {
            if (idBoleta <= 0)
                throw new ArgumentException("El ID de la boleta es obligatorio");

            return await _repository.ListarPorBoletaAsync(idBoleta);
        }

        public async Task<Detalle?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(int idBoleta, int idCamiseta, int cantidad, decimal precioUnit)
        {
            // Validaciones
            if (idBoleta <= 0)
                throw new ArgumentException("El ID de la boleta es obligatorio");
            if (idCamiseta <= 0)
                throw new ArgumentException("El ID de la camiseta es obligatorio");
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");
            if (precioUnit < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo");

            return await _repository.InsertarAsync(idBoleta, idCamiseta, cantidad, precioUnit);
        }

        public async Task<int> ActualizarAsync(int id, int cantidad, decimal precioUnit)
        {
            // Validaciones
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");
            if (precioUnit < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo");

            return await _repository.ActualizarAsync(id, cantidad, precioUnit);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}