namespace Veterinaria.Domain.Entities;

public class Mascota
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string? Raza { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public decimal? Peso { get; set; }
    public bool Activa { get; set; }
}