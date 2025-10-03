using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Services
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> GetAllAsync(string? nombre, string? categoria, int page = 1, int pageSize = 10);
        Task<ProductoDTO?> GetByIdAsync(int id);
        Task<ProductoDTO> CreateAsync(ProductoCreateUpdateDTO dto);
        Task<ProductoDTO?> UpdateAsync(int id, ProductoCreateUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProductoDTO>> GetLowStockAsync(int threshold = 5);
    }
}
