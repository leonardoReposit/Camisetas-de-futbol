using FutbolCamisetasAPI.DTO.Boletas;
using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;

namespace FutbolCamisetasAPI.Services
{
    public class BoletaService
    {
        private readonly IBoletaRepository _boletaRepository;
        private readonly IDetalleRepository _detalleRepository;
        private readonly ICamisetasRepository _camisetaRepository;

        public BoletaService(IBoletaRepository boletaRepository, IDetalleRepository detalleRepository, ICamisetasRepository camisetaRepository)
        {
            _boletaRepository = boletaRepository;
            _detalleRepository = detalleRepository;
            _camisetaRepository = camisetaRepository;
        }

        public async Task<IEnumerable<Boleta>> ListarAsync(int? idUsuario = null)
        {
            return await _boletaRepository.ListarAsync(idUsuario);
        }

        public async Task<Boleta?> ObtenerAsync(int id)
        {
            return await _boletaRepository.ObtenerAsync(id);
        }

        public async Task<int> CheckoutAsync(int idUsuario, List<CheckoutItemDTO> items)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El ID del usuario es obligatorio");
            if (items == null || items.Count == 0)
                throw new ArgumentException("Debe agregar al menos un item");

            foreach (var item in items)
            {
                var camiseta = await _camisetaRepository.ObtenerAsync(item.IdCamiseta);
                if (camiseta == null)
                    throw new ArgumentException($"Camiseta ID {item.IdCamiseta} no encontrada");
                if (camiseta.Stock < item.Cantidad)
                    throw new ArgumentException($"Stock insuficiente para '{camiseta.Nombre}' (talla {camiseta.Talla}): disponible {camiseta.Stock}, solicitado {item.Cantidad}");
            }

            var total = items.Sum(i => i.Cantidad * i.PrecioUnit);
            var idBoleta = await _boletaRepository.InsertarAsync(idUsuario, total);

            foreach (var item in items)
            {
                await _detalleRepository.InsertarAsync(idBoleta, item.IdCamiseta, item.Cantidad, item.PrecioUnit);
                await _camisetaRepository.DescontarStockAsync(item.IdCamiseta, item.Cantidad);
            }

            return idBoleta;
        }

        public async Task<int> InsertarAsync(int idUsuario, decimal total)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El ID del usuario es obligatorio");
            if (total < 0)
                throw new ArgumentException("El total no puede ser negativo");

            return await _boletaRepository.InsertarAsync(idUsuario, total);
        }

        public async Task<int> ActualizarAsync(int id, decimal total)
        {
            if (total < 0)
                throw new ArgumentException("El total no puede ser negativo");

            return await _boletaRepository.ActualizarAsync(id, total);
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _boletaRepository.EliminarAsync(id);
        }
    }
}