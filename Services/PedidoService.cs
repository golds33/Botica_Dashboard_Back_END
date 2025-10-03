using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;
using System.Linq; // Necesario para Select

namespace BoticaOnlineAPI.Services
{
    // Asegúrate de que tu IPedidoService también tiene la firma actualizada:
    // Task<PedidoDTO?> GetByIdAsync(int id, int? clienteId = null);
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repo;
        private readonly IProductoRepository _productoRepo;

        public PedidoService(IPedidoRepository repo, IProductoRepository productoRepo)
        {
            _repo = repo;
            _productoRepo = productoRepo;
        }
        
        // Obtener todos los pedidos (Usado para modo Admin)
        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
        
        // Crear un nuevo pedido
        public async Task<PedidoDTO> CreateAsync(PedidoCreateDTO dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new Exception("No se pueden crear pedidos sin productos.");

            var pedido = new Pedido
            {
                ClienteId = dto.ClienteId,
                DireccionEnvio = dto.DireccionEnvio,
                PrescripcionId = dto.PrescripcionId,
                PedidoItems = new List<PedidoItem>()
            };

            // 1. Descontar stock y marcar productos para actualización
            foreach (var item in dto.Items)
            {
                var producto = await _productoRepo.GetByIdAsync(item.ProductoId);
                
                // **Validaciones cruciales antes de guardar**
                if (producto == null)
                    throw new Exception($"Producto ID {item.ProductoId} no encontrado. Por favor, verifica tus datos de prueba.");
                if (producto.Stock < item.Cantidad)
                    throw new Exception($"Stock insuficiente para el producto {producto.Nombre}. Stock actual: {producto.Stock}, solicitado: {item.Cantidad}.");

                // Descontamos el stock. Entity Framework rastrea este cambio.
                producto.Stock -= item.Cantidad; 

                // Lógica crucial: Solo llamamos a UpdateAsync/MarkAsUpdated para rastrear el cambio de stock.
                await _productoRepo.UpdateAsync(producto); 

                // Añadimos el item al pedido en memoria
                pedido.PedidoItems.Add(new PedidoItem
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio 
                });
            }

            // 2. Guardar TODO (Pedido, PedidoItems, y Producto.Stock actualizado) en una ÚNICA transacción.
            var creado = await _repo.AddAsync(pedido);
            
            return MapToDTO(creado);
        }

        // Obtener pedido por ID con control de acceso por cliente
        // MODIFICACIÓN CLAVE: Ahora acepta 'int?' para clienteId.
        public async Task<PedidoDTO?> GetByIdAsync(int id, int? clienteId = null)
        {
            // Opcionalmente, puedes pasar 'clienteId' al repositorio para que filtre en la base de datos,
            // pero para mantener el repositorio simple, lo validamos aquí:
            
            // Asumimos que el Repositorio trae el pedido SOLO por ID por ahora:
            var pedido = await _repo.GetByIdAsync(id); 
            
            if (pedido == null) 
                return null;
            
            // LÓGICA DE VALIDACIÓN DE ACCESO:
            // 1. Si 'clienteId' tiene valor (Modo Cliente), y el ID del pedido no coincide con el cliente, se deniega el acceso.
            // 2. Si 'clienteId' es null (Modo Admin), se permite el acceso.
            if (clienteId.HasValue && pedido.ClienteId != clienteId.Value) 
                return null; // Acceso denegado (El pedido existe, pero no pertenece al cliente especificado)
                
            // Si 'clienteId' es nulo o si coincide con el pedido.ClienteId, devolvemos el DTO.
            return MapToDTO(pedido);
        }

        // Obtener pedidos por cliente específico
        public async Task<IEnumerable<PedidoDTO>> GetByClienteAsync(int clienteId)
        {
            var pedidos = await _repo.GetByClienteIdAsync(clienteId);
            return pedidos.Select(MapToDTO);
        }

        // Actualizar el estado de un pedido
        public async Task<PedidoDTO?> UpdateEstadoAsync(int id, PedidoUpdateEstadoDTO dto)
        {
            var pedido = await _repo.GetByIdAsync(id);
            if (pedido == null) return null;

            if (!Enum.TryParse<EstadoPedido>(dto.Estado, true, out var estado))
                throw new Exception("Estado inválido.");

            if (pedido.Estado == EstadoPedido.Entregado)
                throw new Exception("No se puede actualizar un pedido ya entregado.");

            pedido.Estado = estado;
            await _repo.UpdateAsync(pedido);

            return MapToDTO(pedido);
        }

        // Mapeador de Pedido a PedidoDTO
        private PedidoDTO MapToDTO(Pedido p)
        {
            return new PedidoDTO
            {
                Id = p.Id,
                ClienteId = p.ClienteId,
                ClienteNombre = p.Cliente?.Nombre ?? "",
                FechaCreacion = p.FechaCreacion,
                Estado = p.Estado.ToString(),
                DireccionEnvio = p.DireccionEnvio,
                PrescripcionId = p.PrescripcionId,
                PrescripcionDescripcion = p.Prescripcion?.Descripcion?? "",
                Items = p.PedidoItems?.Select(pi => new PedidoItemReadDTO
                {
                    ProductoId = pi.ProductoId,
                    ProductoNombre = pi.Producto?.Nombre ?? "",
                    Cantidad = pi.Cantidad,
                    PrecioUnitario = pi.PrecioUnitario
                }).ToList() ?? new List<PedidoItemReadDTO>()
            };
        }

    }
}
