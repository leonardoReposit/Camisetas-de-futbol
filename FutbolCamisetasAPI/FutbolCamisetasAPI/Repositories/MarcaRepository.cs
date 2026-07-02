using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly string _connectionString;

        public MarcaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Marca>> ListarAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Marca>("sp_listar_marcas", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Marca?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Marca>(
                "sp_obtener_marca", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(string nombreMarca, string? imagenUrl)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_marca", new { nombre = nombreMarca, imagen = imagenUrl }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int id, string nombreMarca, bool activo, string? imagenUrl)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_marca", new { id, nombre = nombreMarca, activo, imagen = imagenUrl }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_marca", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
