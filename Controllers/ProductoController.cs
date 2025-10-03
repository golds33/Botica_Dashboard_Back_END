using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _service;

        public ProductoController(IProductoService service)
        {
            _service = service;
        }

        // GET: api/v1/Producto
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? nombre, [FromQuery] string? categoria, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var productos = await _service.GetAllAsync(nombre, categoria, page, pageSize);
            return Ok(productos); // 200 OK
        }

        // GET: api/v1/Producto/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _service.GetByIdAsync(id);
            if (producto == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Producto no encontrado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(producto); // 200 OK
        }

        // GET: api/v1/Producto/stockbajo
        [HttpGet("stockbajo")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5)
        {
            var productos = await _service.GetLowStockAsync(threshold);
            return Ok(productos); // 200 OK
        }

        // POST: api/v1/Producto
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductoCreateUpdateDTO dto)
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

            var producto = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto); // 201 Created
        }

        // PUT: api/v1/Producto/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductoCreateUpdateDTO dto)
        {
            var producto = await _service.UpdateAsync(id, dto);
            if (producto == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Producto no encontrado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(producto); // 200 OK
        }

        // DELETE: api/v1/Producto/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Producto no encontrado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return NoContent(); // 204 No Content
        }
    }
}
