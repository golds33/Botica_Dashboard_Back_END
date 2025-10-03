using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PrescripcionController : ControllerBase
    {
        private readonly IPrescripcionService _service;

        // Solo un constructor, usando el service
        public PrescripcionController(IPrescripcionService service)
        {
            _service = service;
        }

        // GET: api/v1/Prescripcion
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Prescripcion>>> Get()
        {
            var prescripciones = await _service.GetAllAsync();
            return Ok(prescripciones);
        }

        // POST: api/v1/Prescripcion
        [HttpPost]
        public async Task<IActionResult> Upload([FromBody] PrescripcionUploadDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    Status = 400,
                    Message = "Datos inválidos",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            var prescripcion = await _service.UploadAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = prescripcion.Id, clienteId = prescripcion.ClienteId }, prescripcion);
        }

        // PATCH: api/v1/Prescripcion/{id}/validar
        [HttpPatch("{id}/validar")]
        public async Task<IActionResult> Validate(int id, [FromBody] PrescripcionValidarDTO dto)
        {
            var prescripcion = await _service.ValidateAsync(id, dto.Validada);
            if (prescripcion == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Prescripción no encontrada",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(prescripcion);
        }

        // GET: api/v1/Prescripcion/{id}?clienteId=1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] int clienteId)
        {
            var prescripcion = await _service.GetByIdAsync(id, clienteId);
            if (prescripcion == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Prescripción no encontrada o no autorizada",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(prescripcion);
        }

        // GET: api/v1/Prescripcion/cliente/{clienteId}
        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> GetByCliente(int clienteId)
        {
            var prescripciones = await _service.GetByClienteAsync(clienteId);
            return Ok(prescripciones);
        }
        [HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] PrescripcionUploadDTO dto)
{
    var prescripcion = await _service.UpdateAsync(id, dto);
    if (prescripcion == null)
        return NotFound(new
        {
            Status = 404,
            Message = "Prescripción no encontrada",
            Timestamp = DateTime.UtcNow,
            Path = HttpContext.Request.Path
        });

    return Ok(prescripcion);
}

[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var eliminado = await _service.DeleteAsync(id);
    if (!eliminado)
        return NotFound(new
        {
            Status = 404,
            Message = "Prescripción no encontrada",
            Timestamp = DateTime.UtcNow,
            Path = HttpContext.Request.Path
        });

    return NoContent();
}

    }
}