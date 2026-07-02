using FutbolCamisetasAPI.DTO.ROLES;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class RolesController : ControllerBase
    {
        private readonly RolService _service;

        public RolesController(RolService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var roles = await _service.ListarAsync();
            var response = roles.Select(r => new RolResponseDTO
            {
                IdRol = r.IdRol,
                NombreRol = r.NombreRol
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var rol = await _service.ObtenerAsync(id);
            if (rol == null)
                return NotFound($"Rol con ID {id} no encontrado");

            return Ok(new RolResponseDTO
            {
                IdRol = rol.IdRol,
                NombreRol = rol.NombreRol
            });
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] RolRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreRol))
                return BadRequest("El nombre del rol es obligatorio");

            try
            {
                var id = await _service.InsertarAsync(request.NombreRol);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdRol = id, request.NombreRol });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] RolRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreRol))
                return BadRequest("El nombre del rol es obligatorio");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.NombreRol);
                if (filas == 0)
                    return NotFound($"Rol con ID {id} no encontrado");

                return Ok(new { Mensaje = "Rol actualizado correctamente", IdRol = id });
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
                return NotFound($"Rol con ID {id} no encontrado");

            return Ok(new { Mensaje = "Rol eliminado correctamente", IdRol = id });
        }
    }
}