using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Services
{
    public interface IPedidoService
    {
        Task<IEnumerable<Pedido>> GetAllAsync();
        Task<PedidoDTO> GetByIdAsync(int id, int? clienteId = null); 
        Task<IEnumerable<PedidoDTO>> GetByClienteAsync(int clienteId);
        Task<PedidoDTO> CreateAsync(PedidoCreateDTO dto);
        Task<PedidoDTO?> UpdateEstadoAsync(int id, PedidoUpdateEstadoDTO dto);
    }
}
