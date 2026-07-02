using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class CamisetaRepository : ICamisetasRepository
    {
        private readonly string _connectionString;

        public CamisetaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Camiseta>> ListarAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Camiseta>("sp_listar_camisetas", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Camiseta?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<Camiseta>(
                "sp_obtener_camiseta", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_camiseta",
                new { id_equipo = idEquipo, id_marca = idMarca, id_tipo = idTipo, nombre, talla, precio, stock, imagen = imagenUrl },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int id, int idEquipo, int idMarca, int idTipo, string nombre, string talla, decimal precio, int stock, string? imagenUrl, bool activo)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_camiseta",
                new { id, id_equipo = idEquipo, id_marca = idMarca, id_tipo = idTipo, nombre, talla, precio, stock, imagen = imagenUrl, activo },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> DescontarStockAsync(int id, int cantidad)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_descontar_stock", new { id, cantidad }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_camiseta", new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
