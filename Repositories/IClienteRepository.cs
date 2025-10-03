using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public interface IClienteRepository
    {
        Task<Cliente?> GetByIdAsync(int id);
        Task<Cliente> AddAsync(Cliente cliente);
        Task<Cliente?> UpdateAsync(Cliente cliente);
        Task<IEnumerable<Pedido>?> GetPedidosAsync(int clienteId);
        Task<Cliente?> GetByEmailAsync(string email);
        Task<IEnumerable<Cliente>> GetAllAsync();
        Task DeleteAsync(Cliente cliente); 
        
    }
}
