using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }
        // GET: api/v1/Cliente
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _service.GetAllAsync();
            return Ok(clientes);
        }



        // POST: api/v1/Cliente/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] ClienteRegisterDTO dto)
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

            var cliente = await _service.RegisterAsync(dto);
            return CreatedAtAction(nameof(GetProfile), new { id = cliente.Id }, cliente); // 201 Created
        }

        // GET: api/v1/Cliente/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var cliente = await _service.GetByIdAsync(id);
            if (cliente == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Cliente no encontrado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(cliente); // 200 OK
        }

        // PUT: api/v1/Cliente/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDTO dto)
        {
            var cliente = await _service.UpdateAsync(id, dto);
            if (cliente == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Cliente no encontrado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(cliente); // 200 OK
        }

        // GET: api/v1/Cliente/{id}/pedidos
        [HttpGet("{id}/pedidos")]
        public async Task<IActionResult> GetPedidos(int id)
        {
            var pedidos = await _service.GetPedidosAsync(id);
            if (pedidos == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Cliente no encontrado o sin pedidos",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(pedidos); // 200 OK
        }
       // DELETE: api/v1/Cliente/{id}
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var result = await _service.DeleteAsync(id);
    if (!result)
        return NotFound(new
        {
            Status = 404,
            Message = "Cliente no encontrado",
            Timestamp = DateTime.UtcNow,
            Path = HttpContext.Request.Path
        });

    return NoContent();
}

    }
}
