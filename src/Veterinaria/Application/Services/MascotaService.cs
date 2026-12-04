using Veterinaria.Application.Dtos;
using Veterinaria.Application.Interfaces;
using Veterinaria.Domain.Entities;

namespace Veterinaria.Application.Services;

public class MascotaService : IMascotaService
{
    private readonly IRepository<Mascota> _repository;

    public MascotaService(IRepository<Mascota> repository) => _repository = repository;

    public async Task<List<MascotaDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(null, ct);
        return items.OrderBy(x => x.Id).Select(ToDto).ToList();
    }

    public async Task<MascotaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        return e is null ? null : ToDto(e);
    }

    public async Task<MascotaDto> CreateAsync(MascotaDto dto, CancellationToken ct = default)
    {
        var e = new Mascota();
        Apply(e, dto, true);
        await _repository.AddAsync(e, ct);
        return ToDto(e);
    }

    public async Task<MascotaDto?> UpdateAsync(int id, MascotaDto dto, CancellationToken ct = default)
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
        return items.OrderBy(x => x.Nombre).Select(x => new LookupDto(x.Id, x.Nombre)).ToList();
    }

    private static void Apply(Mascota e, MascotaDto d, bool isNew)
    {
        e.Nombre = d.Nombre.Trim();
        e.Especie = d.Especie.Trim();
        e.Raza = d.Raza;
        e.FechaNacimiento = d.FechaNacimiento;
        e.Peso = d.Peso;
        e.Activa = d.Activa;
    }

    private static MascotaDto ToDto(Mascota e) => new()
    {
            Id = e.Id,
            Nombre = e.Nombre,
            Especie = e.Especie,
            Raza = e.Raza,
            FechaNacimiento = e.FechaNacimiento,
            Peso = e.Peso,
            Activa = e.Activa,
    };
}