using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class CamisetasService
    {
        private readonly ICamisetasRepository _repository;

        public CamisetasService(ICamisetasRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Camiseta>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Camiseta?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl)
        {
            if (string.IsNullOrWhiteSpace(talla))
                throw new ArgumentException("La talla es obligatoria");
            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0");
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");

            var tallasValidas = new[] { "XS", "S", "M", "L", "XL", "XXL" };
            if (!tallasValidas.Contains(talla.ToUpper()))
                throw new ArgumentException("Talla inválida. Debe ser XS, S, M, L, XL o XXL");

            return await _repository.InsertarAsync(idEquipo, idMarca, idTipo, nombre, talla.ToUpper(), precio, stock, imagenUrl);
        }

        public async Task<int> ActualizarAsync(int id, int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl, bool activo)
        {
            if (string.IsNullOrWhiteSpace(talla))
                throw new ArgumentException("La talla es obligatoria");
            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0");
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");

            var tallasValidas = new[] { "XS", "S", "M", "L", "XL", "XXL" };
            if (!tallasValidas.Contains(talla.ToUpper()))
                throw new ArgumentException("Talla inválida. Debe ser XS, S, M, L, XL o XXL");

            return await _repository.ActualizarAsync(id, idEquipo, idMarca, idTipo, nombre, talla.ToUpper(), precio, stock, imagenUrl, activo);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _repository.EliminarAsync(id);
        }
    }
}