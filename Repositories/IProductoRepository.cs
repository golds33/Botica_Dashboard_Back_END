using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> GetAllAsync(string? nombre, string? categoria, int page = 1, int pageSize = 10);
        Task<Producto?> GetByIdAsync(int id);
        Task<Producto> AddAsync(Producto producto);
        Task UpdateAsync(Producto producto);
        Task DeleteAsync(Producto producto); // Eliminación lógica
        Task<IEnumerable<Producto>> GetLowStockAsync(int threshold = 5);
    }
}
