using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public interface IPrescripcionRepository
    {Task<Prescripcion?> GetByIdAsync(int id);
Task<Prescripcion> AddAsync(Prescripcion prescripcion);
Task UpdateAsync(Prescripcion prescripcion);
Task DeleteAsync(Prescripcion prescripcion); // 🔥 agregar este
Task<IEnumerable<Prescripcion>> GetAllAsync();
Task<IEnumerable<Prescripcion>> GetByClienteIdAsync(int clienteId);

    }
}
