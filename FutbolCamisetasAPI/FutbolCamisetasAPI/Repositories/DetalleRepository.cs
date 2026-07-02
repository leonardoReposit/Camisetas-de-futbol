using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class DetalleRepository : IDetalleRepository
    {
        private readonly string _connectionString;

        public DetalleRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Detalle>> ListarAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Detalle>("sp_listar_detalles", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Detalle>> ListarPorBoletaAsync(int idBoleta)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Detalle>(
                "sp_listar_detalles_por_boleta",
                new { id_boleta = idBoleta },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Detalle?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Detalle>(
                "sp_obtener_detalle", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(int idBoleta, int idCamiseta, int cantidad, decimal precioUnit)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_detalle",
                new { id_boleta = idBoleta, id_camiseta = idCamiseta, cantidad, precio_unit = precioUnit },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int id, int cantidad, decimal precioUnit)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_detalle",
                new { id, cantidad, precio_unit = precioUnit },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_detalle", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
