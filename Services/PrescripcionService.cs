using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class PrescripcionService : IPrescripcionService
    {
        private readonly IPrescripcionRepository _repo;

        public PrescripcionService(IPrescripcionRepository repo)
        {
            _repo = repo;
        }

        // 🔹 Obtener todas las prescripciones
        public async Task<IEnumerable<PrescripcionDTO>> GetAllAsync()
        {
            var prescripciones = await _repo.GetAllAsync();
            return prescripciones.Select(p => MapToDTO(p));
        }

        // 🔹 Subir nueva prescripción
       public async Task<PrescripcionDTO> UploadAsync(PrescripcionUploadDTO dto)
{
    var prescripcion = new Prescripcion
    {
        ClienteId = dto.ClienteId,
        NombreArchivo = dto.NombreArchivo,
        UrlArchivo = dto.UrlArchivo,
        Descripcion = dto.Descripcion, // 🔹 aquí
        Validada = false
    };

    var creado = await _repo.AddAsync(prescripcion);
    return MapToDTO(creado);
}

        // 🔹 Validar prescripción
        public async Task<PrescripcionDTO?> ValidateAsync(int prescripcionId, bool validada)
        {
            var prescripcion = await _repo.GetByIdAsync(prescripcionId);
            if (prescripcion == null) return null;

            prescripcion.Validada = validada;
            await _repo.UpdateAsync(prescripcion);

            return MapToDTO(prescripcion);
        }

        // 🔹 Obtener prescripción por ID y cliente
        public async Task<PrescripcionDTO?> GetByIdAsync(int id, int clienteId)
        {
            var prescripcion = await _repo.GetByIdAsync(id);
            if (prescripcion == null || prescripcion.ClienteId != clienteId) return null;

            return MapToDTO(prescripcion);
        }

        // 🔹 Obtener prescripciones por cliente
        public async Task<IEnumerable<PrescripcionDTO>> GetByClienteAsync(int clienteId)
        {
            var prescripciones = await _repo.GetByClienteIdAsync(clienteId);
            return prescripciones.Select(p => MapToDTO(p));
        }

        // 🔹 Actualizar prescripción
       public async Task<PrescripcionDTO?> UpdateAsync(int id, PrescripcionUploadDTO dto)
{
    var prescripcion = await _repo.GetByIdAsync(id);
    if (prescripcion == null) return null;

    prescripcion.NombreArchivo = dto.NombreArchivo;
    prescripcion.UrlArchivo = dto.UrlArchivo;
    prescripcion.ClienteId = dto.ClienteId;
    prescripcion.Descripcion = dto.Descripcion; // 🔹 aquí

    await _repo.UpdateAsync(prescripcion);
    return MapToDTO(prescripcion);
}

        // 🔹 Eliminar prescripción
        public async Task<bool> DeleteAsync(int id)
        {
            var prescripcion = await _repo.GetByIdAsync(id);
            if (prescripcion == null) return false;

            await _repo.DeleteAsync(prescripcion);
            return true;
        }

        // 🔹 Mapeo interno a DTO
        private PrescripcionDTO MapToDTO(Prescripcion p)
        {
            return new PrescripcionDTO
            {
                Id = p.Id,
                ClienteId = p.ClienteId,
                NombreCliente = p.Cliente?.Nombre ?? "",
                NombreArchivo = p.NombreArchivo,
                UrlArchivo = p.UrlArchivo,
                Validada = p.Validada,
                FechaSubida = p.FechaSubida,
                Descripcion = p.Descripcion
            };
        }
    }
}
