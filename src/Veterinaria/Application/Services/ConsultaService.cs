using Veterinaria.Application.Dtos;
using Veterinaria.Application.Interfaces;
using Veterinaria.Domain.Entities;

namespace Veterinaria.Application.Services;

public class ConsultaService : IConsultaService
{
    private readonly IRepository<Consulta> _repository;

    public ConsultaService(IRepository<Consulta> repository) => _repository = repository;

    public async Task<List<ConsultaDto>> GetAllAsync(int? mascotaId = null, CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(x => (mascotaId == null || x.MascotaId == mascotaId), ct);
        return items.OrderBy(x => x.Id).Select(ToDto).ToList();
    }

    public async Task<ConsultaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        return e is null ? null : ToDto(e);
    }

    public async Task<ConsultaDto> CreateAsync(ConsultaDto dto, CancellationToken ct = default)
    {
        var e = new Consulta();
        Apply(e, dto, true);
        await _repository.AddAsync(e, ct);
        return ToDto(e);
    }

    public async Task<ConsultaDto?> UpdateAsync(int id, ConsultaDto dto, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        if (e is null) return null;
        Apply(e, dto, false);
        await _repository.UpdateAsync(e, ct);
        return ToDto(e);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        if (e is null) return false;
        await _repository.DeleteAsync(e, ct);
        return true;
    }

    public async Task<List<LookupDto>> LookupAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(null, ct);
        return items.OrderBy(x => x.Veterinario).Select(x => new LookupDto(x.Id, x.Veterinario)).ToList();
    }

    private static void Apply(Consulta e, ConsultaDto d, bool isNew)
    {
        e.MascotaId = d.MascotaId!.Value;
        e.Fecha = d.Fecha ?? default;
        e.Veterinario = d.Veterinario.Trim();
        e.Diagnostico = d.Diagnostico.Trim();
        e.Tratamiento = d.Tratamiento;
        e.Costo = d.Costo ?? default;
    }

    private static ConsultaDto ToDto(Consulta e) => new()
    {
            Id = e.Id,
            MascotaId = e.MascotaId,
            Fecha = e.Fecha,
            Veterinario = e.Veterinario,
            Diagnostico = e.Diagnostico,
            Tratamiento = e.Tratamiento,
            Costo = e.Costo,
    };
}