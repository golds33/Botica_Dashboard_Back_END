using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _service;

        public PedidoController(IPedidoService service)
        {
            _service = service;
        }

        // POST: api/v1/Pedido
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PedidoCreateDTO dto)
        {
            try
            {
                var pedido = await _service.CreateAsync(dto);
                
                // Al usar CreatedAtAction, le pasamos 'clienteId' para asegurar que la ruta se construya correctamente
                // si el método GetById estuviera en otro controlador o si tuviera reglas de enrutamiento más estrictas.
                // Como GetById lo acepta como opcional (int?), este enfoque funciona sin problemas.
                return CreatedAtAction(nameof(GetById), new { id = pedido.Id, clienteId = pedido.ClienteId }, pedido);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    Message = ex.Message,
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });
            }
        }
        
        // GET: api/v1/Pedido (Obtener todos - Modo Admin)
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Requiere que Program.cs esté configurado con ReferenceHandler.IgnoreCycles para evitar el Error 500.
            var pedidos = await _service.GetAllAsync(); 
            return Ok(pedidos);
        }
        
        // GET: api/v1/Pedido/{id}?clienteId={clienteId?}
        [HttpGet("{id}")]
        // CORRECCIÓN CLAVE: Hacemos 'clienteId' opcional ('int? = null') para que la ruta funcione
        // tanto para clientes que especifican su ID, como para administradores (que no especifican ID).
        public async Task<IActionResult> GetById(int id, [FromQuery] int? clienteId = null) 
        {
            var pedido = await _service.GetByIdAsync(id, clienteId);
            if (pedido == null)
                return NotFound(new
                {
                    Status = 404,
                    Message = "Pedido no encontrado o no autorizado",
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });

            return Ok(pedido);
        }

        // GET: api/v1/Pedido/cliente/{clienteId} (Obtener por cliente específico)
        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> GetByCliente(int clienteId)
        {
            var pedidos = await _service.GetByClienteAsync(clienteId);
            return Ok(pedidos);
        }

        // PATCH: api/v1/Pedido/{id}/estado
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(int id, [FromBody] PedidoUpdateEstadoDTO dto)
        {
            try
            {
                var pedido = await _service.UpdateEstadoAsync(id, dto);
                if (pedido == null)
                    return NotFound(new
                    {
                        Status = 404,
                        Message = "Pedido no encontrado",
                        Timestamp = DateTime.UtcNow,
                        Path = HttpContext.Request.Path
                    });

                return Ok(pedido);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    Message = ex.Message,
                    Timestamp = DateTime.UtcNow,
                    Path = HttpContext.Request.Path
                });
            }
        }
    }
}
