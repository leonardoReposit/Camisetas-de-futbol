using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FutbolCamisetasAPI.Models;
using FutbolCamisetasAPI.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace FutbolCamisetasAPI.Services
{
    public class UsuariosService
    {
        private readonly IUsuariosRepository _repository;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        private readonly IConfiguration _configuration;

        public UsuariosService(IUsuariosRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _passwordHasher = new PasswordHasher<Usuario>();
            _configuration = configuration;
        }

        public async Task<IEnumerable<Usuario>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Usuario?> ObtenerAsync(int id)
        {
            return await _repository.ObtenerAsync(id);
        }

        public async Task<int> InsertarAsync(int idRol, string nombre, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña es obligatoria");
            if (password.Length < 6)
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres");

            var hash = _passwordHasher.HashPassword(new Usuario(), password);
            return await _repository.InsertarAsync(idRol, nombre, email, hash);
        }

        public async Task<int> ActualizarAsync(int idUsuario, int idRol, string nombre, string email)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio");

            return await _repository.ActualizarAsync(idUsuario, idRol, nombre, email);
        }

        public async Task<int> EliminarAsync(int idUsuario)
        {
            return await _repository.EliminarAsync(idUsuario);
        }

        public async Task<(Usuario? usuario, string? token)> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña es obligatoria");

            var usuario = await _repository.ObtenerPorEmailAsync(email);
            if (usuario == null)
                return (null, null);

            PasswordVerificationResult result;
            try
            {
                result = _passwordHasher.VerifyHashedPassword(usuario, usuario.Password, password);
            }
            catch
            {
                result = PasswordVerificationResult.Failed;
            }

            if (result == PasswordVerificationResult.Failed)
            {
                if (!string.Equals(usuario.Password, password, StringComparison.Ordinal))
                    return (null, null);

                var hash = _passwordHasher.HashPassword(usuario, password);
                try { await _repository.ActualizarPasswordAsync(usuario.IdUsuario, hash); } catch { }
                usuario.Password = hash;
            }

            var token = GenerateJwtToken(usuario);
            return (usuario, token);
        }

        private string GenerateJwtToken(Usuario usuario)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "DefaultKeyChangeThis123!";
            var issuer = _configuration["Jwt:Issuer"] ?? "FutbolCamisetasAPI";
            var audience = _configuration["Jwt:Audience"] ?? "FutbolCamisetasApp";
            var expireDays = int.Parse(_configuration["Jwt:ExpireDays"] ?? "7");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol?.NombreRol ?? "USUARIO")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(expireDays),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
