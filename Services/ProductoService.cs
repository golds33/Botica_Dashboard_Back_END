using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repo;

        public ProductoService(IProductoRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ProductoDTO>> GetAllAsync(string? nombre, string? categoria, int page = 1, int pageSize = 10)
        {
            var productos = await _repo.GetAllAsync(nombre, categoria, page, pageSize);
            return productos.Select(p => new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Precio = p.Precio,
                Stock = p.Stock
            });
        }

        public async Task<ProductoDTO?> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return null;

            return new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Precio = p.Precio,
                Stock = p.Stock
            };
        }

        public async Task<ProductoDTO> CreateAsync(ProductoCreateUpdateDTO dto)
        {
            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Categoria = dto.Categoria,
                Precio = dto.Precio,
                Stock = dto.Stock
            };

            var creado = await _repo.AddAsync(producto);

            return new ProductoDTO
            {
                Id = creado.Id,
                Nombre = creado.Nombre,
                Categoria = creado.Categoria,
                Precio = creado.Precio,
                Stock = creado.Stock
            };
        }

        public async Task<ProductoDTO?> UpdateAsync(int id, ProductoCreateUpdateDTO dto)
{
    var producto = await _repo.GetByIdAsync(id);
    if (producto == null) return null;

    producto.Nombre = dto.Nombre;
    producto.Categoria = dto.Categoria;
    producto.Precio = dto.Precio;
    producto.Stock = dto.Stock;
    producto.FechaActualizacion = DateTime.UtcNow;

    await _repo.UpdateAsync(producto); // ✅ Ahora guarda cambios

    return new ProductoDTO
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Categoria = producto.Categoria,
        Precio = producto.Precio,
        Stock = producto.Stock
    };
}

        public async Task<bool> DeleteAsync(int id)
        {
            var producto = await _repo.GetByIdAsync(id);
            if (producto == null) return false;

            await _repo.DeleteAsync(producto);
            return true;
        }

        public async Task<IEnumerable<ProductoDTO>> GetLowStockAsync(int threshold = 5)
        {
            var productos = await _repo.GetLowStockAsync(threshold);
            return productos.Select(p => new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Precio = p.Precio,
                Stock = p.Stock
            });
        }
    }
}
