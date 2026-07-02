using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class EquipoRepository : IEquipoRepository
    {
        private readonly string _connectionString;

        public EquipoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Equipo>> ListarAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Equipo>("sp_listar_equipos", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Equipo?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Equipo>(
                "sp_obtener_equipo", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(string nombreEquipo, string? imagenUrl)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_equipo",
                new { nombre_equipo = nombreEquipo, imagen_url = imagenUrl },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int id, string nombreEquipo, string? imagenUrl, bool activo)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_equipo",
                new { id, nombre_equipo = nombreEquipo, imagen_url = imagenUrl, activo },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_equipo", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
