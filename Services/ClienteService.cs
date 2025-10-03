using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repo;

        public ClienteService(IClienteRepository repo)
        {
            _repo = repo;
        }

        // Obtener todos los clientes
        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        // Registrar un cliente
        public async Task<ClienteDTO> RegisterAsync(ClienteRegisterDTO dto)
        {
            // Validar si el email ya existe
            var existing = await _repo.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new Exception("Email ya registrado");

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Password = dto.Password, // En producción, hashear
                Direccion = dto.Direccion,
                Telefono = dto.Telefono
            };

            var creado = await _repo.AddAsync(cliente);

            return new ClienteDTO
            {
                Id = creado.Id,
                Nombre = creado.Nombre,
                Email = creado.Email,
                Direccion = creado.Direccion,
                Telefono = creado.Telefono
            };
        }

        // Obtener cliente por ID
        public async Task<ClienteDTO?> GetByIdAsync(int id)
        {
            var cliente = await _repo.GetByIdAsync(id);
            if (cliente == null) return null;

            return new ClienteDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono
            };
        }

        // Actualizar cliente
        public async Task<ClienteDTO?> UpdateAsync(int id, ClienteUpdateDTO dto)
        {
            var cliente = await _repo.GetByIdAsync(id);
            if (cliente == null) return null;

            cliente.Nombre = dto.Nombre ?? cliente.Nombre;
            cliente.Email = dto.Email ?? cliente.Email;
            cliente.Password = dto.Password ?? cliente.Password;
            cliente.Direccion = dto.Direccion ?? cliente.Direccion;
            cliente.Telefono = dto.Telefono ?? cliente.Telefono;

            var actualizado = await _repo.UpdateAsync(cliente);

            return new ClienteDTO
            {
                Id = actualizado.Id,
                Nombre = actualizado.Nombre,
                Email = actualizado.Email,
                Direccion = actualizado.Direccion,
                Telefono = actualizado.Telefono
            };
        }

        // Eliminar cliente (físico)
        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _repo.GetByIdAsync(id);
            if (cliente == null) return false;

            await _repo.DeleteAsync(cliente);
            return true;
        }

        // Obtener pedidos de un cliente
        public async Task<IEnumerable<object>?> GetPedidosAsync(int clienteId)
        {
            var pedidos = await _repo.GetPedidosAsync(clienteId);
            if (pedidos == null) return null;

            return pedidos.Select(p => new
            {
                p.Id,
                p.FechaCreacion,
                Estado = p.Estado.ToString(),
                p.DireccionEnvio,
                Items = p.PedidoItems?.Select(pi => new
                {
                    pi.ProductoId,
                    pi.Producto.Nombre,
                    pi.Cantidad,
                    pi.PrecioUnitario
                })
            });
        }
    }
}
