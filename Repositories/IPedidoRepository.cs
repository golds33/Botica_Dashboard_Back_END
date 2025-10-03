using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public interface IPedidoRepository
    {
        Task<IEnumerable<Pedido>> GetAllAsync();
        // MODIFICACIÓN: Acepta clienteId opcional, igualando la firma del servicio.
        Task<Pedido?> GetByIdAsync(int id, int? clienteId = null); 
        Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId);
        Task<Pedido> AddAsync(Pedido pedido);
        Task<Pedido?> UpdateAsync(Pedido pedido);
    }
}
