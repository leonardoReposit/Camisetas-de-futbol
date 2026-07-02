using FutbolCamisetasAPI.DTO.Tipo;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class TiposController : ControllerBase
    {
        private readonly TipoService _service;

        public TiposController(TipoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var tipos = await _service.ListarAsync();
            var response = tipos.Select(t => new TipoResponseDTO
            {
                IdTipo = t.IdTipo,
                NombreTipo = t.NombreTipo
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var tipo = await _service.ObtenerAsync(id);
            if (tipo == null)
                return NotFound($"Tipo con ID {id} no encontrado");

            return Ok(new TipoResponseDTO
            {
                IdTipo = tipo.IdTipo,
                NombreTipo = tipo.NombreTipo
            });
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] TipoRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreTipo))
                return BadRequest("El nombre del tipo es obligatorio");

            try
            {
                var id = await _service.InsertarAsync(request.NombreTipo);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdTipo = id, request.NombreTipo });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] TipoRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreTipo))
                return BadRequest("El nombre del tipo es obligatorio");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.NombreTipo);
                if (filas == 0)
                    return NotFound($"Tipo con ID {id} no encontrado");

                return Ok(new { Mensaje = "Tipo actualizado correctamente", IdTipo = id });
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
                return NotFound($"Tipo con ID {id} no encontrado");

            return Ok(new { Mensaje = "Tipo eliminado correctamente", IdTipo = id });
        }
    }
}