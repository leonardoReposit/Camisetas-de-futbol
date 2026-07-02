using FutbolCamisetasAPI.DTO.Usuarios;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuariosService _service;

        public UsuariosController(UsuariosService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _service.ListarAsync();
            var response = usuarios.Select(u => new UsuarioResponseDTO
            {
                IdUsuario = u.IdUsuario,
                Nombre = u.Nombre,
                Email = u.Email,
                NombreRol = u.Rol?.NombreRol ?? ""
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var usuario = await _service.ObtenerAsync(id);
            if (usuario == null)
                return NotFound($"Usuario con ID {id} no encontrado");

            return Ok(new UsuarioResponseDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                NombreRol = usuario.Rol?.NombreRol ?? ""
            });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] UsuarioRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest("El email es obligatorio");
            if (string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("La contraseña es obligatoria");
            if (request.Password.Length < 6)
                return BadRequest("La contraseña debe tener al menos 6 caracteres");

            try
            {
                var idRol = User.Identity?.IsAuthenticated == true ? request.IdRol : 2;
                var id = await _service.InsertarAsync(idRol, request.Nombre, request.Email, request.Password);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdUsuario = id, request.Nombre, request.Email });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] UsuarioRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(request.Email))
                return BadRequest("El email es obligatorio");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.IdRol, request.Nombre, request.Email);
                if (filas == 0)
                    return NotFound($"Usuario con ID {id} no encontrado");

                return Ok(new { Mensaje = "Usuario actualizado correctamente", IdUsuario = id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                var (usuario, token) = await _service.LoginAsync(request.Email, request.Password);
                if (usuario == null || token == null)
                    return Unauthorized(new { Mensaje = "Credenciales inválidas" });

                return Ok(new LoginResponseDTO
                {
                    IdUsuario = usuario.IdUsuario,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email,
                    NombreRol = usuario.Rol?.NombreRol ?? "",
                    Token = token
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var filas = await _service.EliminarAsync(id);
            if (filas == 0)
                return NotFound($"Usuario con ID {id} no encontrado");

            return Ok(new { Mensaje = "Usuario eliminado correctamente", IdUsuario = id });
        }
    }
}