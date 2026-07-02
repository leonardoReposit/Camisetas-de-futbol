using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class BoletaRepository : IBoletaRepository
    {
        private readonly string _connectionString;

        public BoletaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Boleta>> ListarAsync(int? idUsuario = null)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Boleta>(
                "sp_listar_boletas",
                new { id_usuario = idUsuario },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Boleta?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Boleta>(
                "sp_obtener_boleta", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(int idUsuario, decimal total)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_boleta",
                new { id_usuario = idUsuario, total },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int id, decimal total)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_boleta",
                new { id, total },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_boleta", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
