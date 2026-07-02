using FutbolCamisetasAPI.DTO.Detalles;
using FutbolCamisetasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutbolCamisetasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class DetallesController : ControllerBase
    {
        private readonly DetallesService _service;

        public DetallesController(DetallesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var detalles = await _service.ListarAsync();
            var response = detalles.Select(d => new DetalleResponseDTO
            {
                IdDetalle = d.IdDetalle,
                Cantidad = d.Cantidad,
                PrecioUnit = d.PrecioUnit,
                Subtotal = d.Subtotal,
                NombreCamiseta = d.NombreCamiseta ?? "",
                NombreMarca = d.NombreMarca ?? "",
                NombreTipo = d.NombreTipo ?? ""
            });
            return Ok(response);
        }

        [HttpGet("por-boleta/{idBoleta}")]
        public async Task<IActionResult> ListarPorBoleta(int idBoleta)
        {
            try
            {
                var detalles = await _service.ListarPorBoletaAsync(idBoleta);
                var response = detalles.Select(d => new DetalleResponseDTO
                {
                    IdDetalle = d.IdDetalle,
                    Cantidad = d.Cantidad,
                    PrecioUnit = d.PrecioUnit,
                    Subtotal = d.Subtotal,
                    NombreCamiseta = d.NombreCamiseta ?? "",
                    NombreMarca = d.NombreMarca ?? "",
                    NombreTipo = d.NombreTipo ?? ""
                });
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var detalle = await _service.ObtenerAsync(id);
            if (detalle == null)
                return NotFound($"Detalle con ID {id} no encontrado");

            return Ok(new DetalleResponseDTO
            {
                IdDetalle = detalle.IdDetalle,
                Cantidad = detalle.Cantidad,
                PrecioUnit = detalle.PrecioUnit,
                Subtotal = detalle.Subtotal,
                NombreCamiseta = detalle.NombreCamiseta ?? "",
                NombreMarca = detalle.NombreMarca ?? "",
                NombreTipo = detalle.NombreTipo ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] DetalleRequestDTO request)
        {
            if (request.IdBoleta <= 0)
                return BadRequest("El ID de la boleta es obligatorio");
            if (request.IdCamiseta <= 0)
                return BadRequest("El ID de la camiseta es obligatorio");
            if (request.Cantidad <= 0)
                return BadRequest("La cantidad debe ser mayor a 0");
            if (request.PrecioUnit < 0)
                return BadRequest("El precio unitario no puede ser negativo");

            try
            {
                var id = await _service.InsertarAsync(request.IdBoleta, request.IdCamiseta, request.Cantidad, request.PrecioUnit);
                return CreatedAtAction(nameof(Obtener), new { id }, new { IdDetalle = id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] DetalleRequestDTO request)
        {
            if (request.Cantidad <= 0)
                return BadRequest("La cantidad debe ser mayor a 0");
            if (request.PrecioUnit < 0)
                return BadRequest("El precio unitario no puede ser negativo");

            try
            {
                var filas = await _service.ActualizarAsync(id, request.Cantidad, request.PrecioUnit);
                if (filas == 0)
                    return NotFound($"Detalle con ID {id} no encontrado");

                return Ok(new { Mensaje = "Detalle actualizado correctamente", IdDetalle = id });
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
                return NotFound($"Detalle con ID {id} no encontrado");

            return Ok(new { Mensaje = "Detalle eliminado correctamente", IdDetalle = id });
        }
    }
}