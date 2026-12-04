namespace Veterinaria.Domain.Entities;

public class Consulta
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public DateTime Fecha { get; set; }
    public string Veterinario { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string? Tratamiento { get; set; }
    public decimal Costo { get; set; }

    public Mascota? Mascota { get; set; }
}