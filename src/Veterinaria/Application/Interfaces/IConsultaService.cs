using Veterinaria.Application.Dtos;

namespace Veterinaria.Application.Interfaces;

public interface IConsultaService
{
    Task<List<ConsultaDto>> GetAllAsync(int? mascotaId = null, CancellationToken ct = default);
    Task<ConsultaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ConsultaDto> CreateAsync(ConsultaDto dto, CancellationToken ct = default);
    Task<ConsultaDto?> UpdateAsync(int id, ConsultaDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<List<LookupDto>> LookupAsync(CancellationToken ct = default);
}