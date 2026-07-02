using FutbolCamisetasAPI.DTO.Equipos;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class EquiposController : ControllerBase
    {
        private readonly EquiposService _service;

        public EquiposController(EquiposService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var equipos = await _service.ListarAsync();
            var response = equipos.Select(e => new EquipoResponseDTO
            {
                IdEquipo = e.IdEquipo,
                NombreEquipo = e.NombreEquipo,
                ImagenUrl = e.ImagenUrl,
                Activo = e.Activo
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var equipo = await _service.ObtenerAsync(id);
            if (equipo == null)
                return NotFound($"Equipo con ID {id} no encontrado");

            return Ok(new EquipoResponseDTO
            {
                IdEquipo = equipo.IdEquipo,
                NombreEquipo = equipo.NombreEquipo,
                ImagenUrl = equipo.ImagenUrl,
                Activo = equipo.Activo
            });
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] EquipoRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreEquipo))
                return BadRequest("El nombre del equipo es obligatorio");

            try
            {
                var id = await _service.InsertarAsync(request.NombreEquipo, request.ImagenUrl);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdEquipo = id, request.NombreEquipo });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] EquipoRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreEquipo))
                return BadRequest("El nombre del equipo es obligatorio");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.NombreEquipo, request.ImagenUrl, request.Activo);
                if (filas == 0)
                    return NotFound($"Equipo con ID {id} no encontrado");

                return Ok(new { Mensaje = "Equipo actualizado correctamente", IdEquipo = id });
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
                return NotFound($"Equipo con ID {id} no encontrado");

            return Ok(new { Mensaje = "Equipo eliminado correctamente", IdEquipo = id });
        }
    }
}
