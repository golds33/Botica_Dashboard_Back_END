using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BoticaOnlineAPI.Services
{
    public interface IPrescripcionService
    {
        Task<PrescripcionDTO> UploadAsync(PrescripcionUploadDTO dto);
        Task<PrescripcionDTO?> UpdateAsync(int id, PrescripcionUploadDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<PrescripcionDTO?> ValidateAsync(int prescripcionId, bool validada);
        Task<PrescripcionDTO?> GetByIdAsync(int id, int clienteId);
        Task<IEnumerable<PrescripcionDTO>> GetByClienteAsync(int clienteId);
        Task<IEnumerable<PrescripcionDTO>> GetAllAsync();
    }
}
