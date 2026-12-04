using Veterinaria.Application.Dtos;

namespace Veterinaria.Application.Interfaces;

public interface IMascotaService
{
    Task<List<MascotaDto>> GetAllAsync(CancellationToken ct = default);
    Task<MascotaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MascotaDto> CreateAsync(MascotaDto dto, CancellationToken ct = default);
    Task<MascotaDto?> UpdateAsync(int id, MascotaDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<List<LookupDto>> LookupAsync(CancellationToken ct = default);
}