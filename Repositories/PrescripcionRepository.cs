using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class PrescripcionRepository : IPrescripcionRepository
    {
        private readonly ApplicationDbContext _context;

        public PrescripcionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener por ID
        public async Task<Prescripcion?> GetByIdAsync(int id)
        {
            return await _context.Prescripciones
                .Include(p => p.Cliente)
                .Include(p => p.Pedidos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Obtener todas
        public async Task<IEnumerable<Prescripcion>> GetAllAsync()
        {
            return await _context.Prescripciones
                .Include(p => p.Cliente)
                .Include(p => p.Pedidos)
                .ToListAsync();
        }

        // Obtener por cliente
        public async Task<IEnumerable<Prescripcion>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Prescripciones
                .Where(p => p.ClienteId == clienteId)
                .Include(p => p.Cliente)
                .Include(p => p.Pedidos)
                .ToListAsync();
        }

        // Agregar nueva prescripción
        public async Task<Prescripcion> AddAsync(Prescripcion prescripcion)
        {
            _context.Prescripciones.Add(prescripcion);
            await _context.SaveChangesAsync();
            return prescripcion;
        }

        // Actualizar prescripción existente
        public async Task UpdateAsync(Prescripcion prescripcion)
        {
            _context.Prescripciones.Update(prescripcion);
            await _context.SaveChangesAsync();
        }

        // Eliminar prescripción
        public async Task DeleteAsync(Prescripcion prescripcion)
        {
            _context.Prescripciones.Remove(prescripcion);
            await _context.SaveChangesAsync();
        }
    }
}
