using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ApplicationDbContext _context;

        public PedidoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            // Incluir detalles (ítems) para que el frontend tenga toda la información
            return await _context.Pedidos
                .Include(p => p.Cliente) // Incluimos Cliente
                .Include(p => p.PedidoItems) 
                    .ThenInclude(pi => pi.Producto)
                .ToListAsync();
        }
        
        // MODIFICACIÓN: La firma ahora acepta clienteId opcional.
        // La implementación solo busca por ID.
        public async Task<Pedido?> GetByIdAsync(int id, int? clienteId = null) 
        {
            // Nota: clienteId es ignorado aquí, ya que la validación de acceso la hace el servicio.
            return await _context.Pedidos
                .Include(p => p.Cliente) 
                .Include(p => p.PedidoItems)
                    .ThenInclude(pi => pi.Producto) 
                .Include(p => p.Prescripcion) 
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Pedidos
                .Include(p => p.Cliente) 
                .Include(p => p.PedidoItems)
                    .ThenInclude(pi => pi.Producto)
                .Include(p => p.Prescripcion)
                .Where(p => p.ClienteId == clienteId)
                .ToListAsync();
        }

        public async Task<Pedido> AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }

        public async Task<Pedido?> UpdateAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }
    }
}
