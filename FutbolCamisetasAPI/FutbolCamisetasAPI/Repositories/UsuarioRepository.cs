using Dapper;
using FutbolCamisetasAPI.Models;
using Microsoft.Data.SqlClient;

namespace FutbolCamisetasAPI.Repositories
{
    public class UsuarioRepository : IUsuariosRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Usuario>> ListarAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            var result = await conn.QueryAsync<Usuario, Rol, Usuario>(
                "sp_listar_usuarios",
                (usuario, rol) => { usuario.Rol = rol; return usuario; },
                splitOn: "NombreRol",
                commandType: System.Data.CommandType.StoredProcedure);
            return result;
        }

        public async Task<Usuario?> ObtenerAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            var result = await conn.QueryAsync<Usuario, Rol, Usuario>(
                "sp_obtener_usuario",
                (usuario, rol) => { usuario.Rol = rol; return usuario; },
                new { id },
                splitOn: "NombreRol",
                commandType: System.Data.CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public async Task<int> InsertarAsync(int idRol, string nombre, string email, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_insertar_usuario",
                new { id_rol = idRol, nombre, email, password },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarAsync(int idUsuario, int idRol, string nombre, string email)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_usuario",
                new { id = idUsuario, id_rol = idRol, nombre, email },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> EliminarAsync(int idUsuario)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_eliminar_usuario", new { id = idUsuario },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> ActualizarPasswordAsync(int idUsuario, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "sp_actualizar_usuario_password",
                new { id = idUsuario, password },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            using var conn = new SqlConnection(_connectionString);
            var result = await conn.QueryAsync<Usuario, Rol, Usuario>(
                "sp_obtener_usuario_por_email",
                (usuario, rol) => { usuario.Rol = rol; return usuario; },
                new { email },
                splitOn: "NombreRol",
                commandType: System.Data.CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }
    }
}
