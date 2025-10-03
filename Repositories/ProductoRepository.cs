using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync(string? nombre, string? categoria, int page = 1, int pageSize = 10)
        {
            var query = _context.Productos.Where(p => !p.Eliminado);

            if (!string.IsNullOrEmpty(nombre))
                query = query.Where(p => p.Nombre.Contains(nombre));

            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(p => p.Categoria.Contains(categoria));

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _context.Productos.FirstOrDefaultAsync(p => p.Id == id && !p.Eliminado);
        }

        public async Task<Producto> AddAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

     public async Task UpdateAsync(Producto producto)
{
    _context.Productos.Update(producto);
    await _context.SaveChangesAsync(); // 🔥 Importante: sin esto no se guardan cambios
}

        public async Task DeleteAsync(Producto producto)
        {
            producto.Eliminado = true; // Eliminación lógica
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> GetLowStockAsync(int threshold = 5)
        {
            return await _context.Productos
                .Where(p => p.Stock <= threshold && !p.Eliminado)
                .ToListAsync();
        }
    }
}
