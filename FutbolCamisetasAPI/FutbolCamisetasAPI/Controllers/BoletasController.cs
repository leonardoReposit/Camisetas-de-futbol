using FutbolCamisetasAPI.DTO.Boletas;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BoletasController : ControllerBase
    {
        private readonly BoletaService _service;

        public BoletasController(BoletaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int? idUsuario = null)
        {
            var boletas = await _service.ListarAsync(idUsuario);
            var response = boletas.Select(b => new BoletaResponseDTO
            {
                IdBoleta = b.IdBoleta,
                FechaVenta = b.FechaVenta,
                Total = b.Total,
                NombreUsuario = b.NombreUsuario ?? "",
                EmailUsuario = b.EmailUsuario ?? ""
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var boleta = await _service.ObtenerAsync(id);
            if (boleta == null)
                return NotFound($"Boleta con ID {id} no encontrada");

            return Ok(new BoletaResponseDTO
            {
                IdBoleta = boleta.IdBoleta,
                FechaVenta = boleta.FechaVenta,
                Total = boleta.Total,
                NombreUsuario = boleta.NombreUsuario ?? "",
                EmailUsuario = boleta.EmailUsuario ?? ""
            });
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDTO request)
        {
            if (request.IdUsuario <= 0)
                return BadRequest("El ID del usuario es obligatorio");
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest("Debe agregar al menos un item");

            try
            {
                var idBoleta = await _service.CheckoutAsync(request.IdUsuario, request.Items);
                return CreatedAtAction(nameof(Obtener), new { id = idBoleta }, new { IdBoleta = idBoleta });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error interno: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] BoletaRequestDTO request)
        {
            if (request.IdUsuario <= 0)
                return BadRequest("El ID del usuario es obligatorio");
            if (request.Total < 0)
                return BadRequest("El total no puede ser negativo");

            try
            {
                var id = await _service.InsertarAsync(request.IdUsuario, request.Total);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdBoleta = id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] BoletaRequestDTO request)
        {
            if (request.Total < 0)
                return BadRequest("El total no puede ser negativo");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.Total);
                if (filas == 0)
                    return NotFound($"Boleta con ID {id} no encontrada");

                return Ok(new { Mensaje = "Boleta actualizada correctamente", IdBoleta = id });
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
                return NotFound($"Boleta con ID {id} no encontrada");

            return Ok(new { Mensaje = "Boleta eliminada correctamente", IdBoleta = id });
        }
    }
}