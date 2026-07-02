using FutbolCamisetasAPI.DTO.Camisetas;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CamisetasController : ControllerBase
    {
        private readonly CamisetasService _service;

        public CamisetasController(CamisetasService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] bool? activo = null)
        {
            var camisetas = await _service.ListarAsync();
            var response = camisetas
                .Where(c => activo == null || c.Activo == activo.Value)
                .Select(c => new CamisetaResponseDTO
            {
                IdCamiseta = c.IdCamiseta,
                Nombre = c.Nombre,
                Talla = c.Talla,
                Precio = c.Precio,
                Stock = c.Stock,
                Activo = c.Activo,
                ImagenUrl = c.ImagenUrl,
                IdEquipo = c.IdEquipo,
                IdMarca = c.IdMarca,
                IdTipo = c.IdTipo,
                NombreEquipo = c.NombreEquipo ?? "",
                NombreMarca = c.NombreMarca ?? "",
                NombreTipo = c.NombreTipo ?? ""
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var camiseta = await _service.ObtenerAsync(id);
            if (camiseta == null)
                return NotFound($"Camiseta con ID {id} no encontrada");

            return Ok(new CamisetaResponseDTO
            {
                IdCamiseta = camiseta.IdCamiseta,
                Nombre = camiseta.Nombre,
                Talla = camiseta.Talla,
                Precio = camiseta.Precio,
                Stock = camiseta.Stock,
                Activo = camiseta.Activo,
                ImagenUrl = camiseta.ImagenUrl,
                IdEquipo = camiseta.IdEquipo,
                IdMarca = camiseta.IdMarca,
                IdTipo = camiseta.IdTipo,
                NombreEquipo = camiseta.NombreEquipo ?? "",
                NombreMarca = camiseta.NombreMarca ?? "",
                NombreTipo = camiseta.NombreTipo ?? ""
            });
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] CamisetaRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(request.Talla))
                return BadRequest("La talla es obligatoria");
            if (request.Precio <= 0)
                return BadRequest("El precio debe ser mayor a 0");
            if (request.Stock < 0)
                return BadRequest("El stock no puede ser negativo");

            try
            {
                var id = await _service.InsertarAsync(
                    request.IdEquipo, request.IdMarca, request.IdTipo, request.Nombre,
                    request.Talla, request.Precio, request.Stock, request.ImagenUrl
                );

                return CreatedAtAction(nameof(Obtener), new { id }, new { IdCamiseta = id, request.Nombre });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CamisetaRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(request.Talla))
                return BadRequest("La talla es obligatoria");
            if (request.Precio <= 0)
                return BadRequest("El precio debe ser mayor a 0");
            if (request.Stock < 0)
                return BadRequest("El stock no puede ser negativo");

            try
            {
                var filas = await _service.ActualizarAsync(
                    id, request.IdEquipo, request.IdMarca, request.IdTipo, request.Nombre,
                    request.Talla, request.Precio, request.Stock, request.ImagenUrl, request.Activo
                );

                if (filas == 0)
                    return NotFound($"Camiseta con ID {id} no encontrada");

                return Ok(new { Mensaje = "Camiseta actualizada correctamente", IdCamiseta = id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var filas = await _service.EliminarAsync(id);
            if (filas == 0)
                return NotFound($"Camiseta con ID {id} no encontrada");

            return Ok(new { Mensaje = "Camiseta eliminada correctamente", IdCamiseta = id });
        }
    }
}