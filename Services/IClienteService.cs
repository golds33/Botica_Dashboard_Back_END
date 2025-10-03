using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Services
{
    public interface IClienteService
    {
        Task<ClienteDTO> RegisterAsync(ClienteRegisterDTO dto);
        Task<ClienteDTO?> GetByIdAsync(int id);
        Task<ClienteDTO?> UpdateAsync(int id, ClienteUpdateDTO dto);
        Task<IEnumerable<object>?> GetPedidosAsync(int clienteId); // Podemos crear un DTO de pedidos si se desea
        Task<IEnumerable<Cliente>> GetAllAsync();
        Task<bool> DeleteAsync(int id);


    }
}
