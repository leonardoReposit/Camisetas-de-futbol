using FutbolCamisetasAPI.DTO.Marcas;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class MarcasController : ControllerBase
    {
        private readonly MarcaService _service;

        public MarcasController(MarcaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var marcas = await _service.ListarAsync();
            var response = marcas.Select(m => new MarcaResponseDTO
            {
                IdMarca = m.IdMarca,
                NombreMarca = m.NombreMarca,
                Activo = m.Activo,
                ImagenUrl = m.ImagenUrl
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var marca = await _service.ObtenerAsync(id);
            if (marca == null)
                return NotFound($"Marca con ID {id} no encontrada");

            return Ok(new MarcaResponseDTO
            {
                IdMarca = marca.IdMarca,
                NombreMarca = marca.NombreMarca,
                Activo = marca.Activo,
                ImagenUrl = marca.ImagenUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] MarcaRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreMarca))
                return BadRequest("El nombre de la marca es obligatorio");

            try
            {
                var id = await _service.InsertarAsync(request.NombreMarca, request.ImagenUrl);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdMarca = id, request.NombreMarca, Activo = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] MarcaRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreMarca))
                return BadRequest("El nombre de la marca es obligatorio");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.NombreMarca, request.Activo, request.ImagenUrl);
                if (filas == 0)
                    return NotFound($"Marca con ID {id} no encontrada");

                return Ok(new { Mensaje = "Marca actualizada correctamente", IdMarca = id });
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
                return NotFound($"Marca con ID {id} no encontrada");

            return Ok(new { Mensaje = "Marca eliminada correctamente", IdMarca = id });
        }
    }
}