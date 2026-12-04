using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.Dtos;

public class MascotaDto
{
    public int? Id { get; set; }
    [Required(ErrorMessage = "Nombre es obligatorio.")]
    [MaxLength(60, ErrorMessage = "Nombre admite maximo 60 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "Especie es obligatorio.")]
    [MaxLength(40, ErrorMessage = "Especie admite maximo 40 caracteres.")]
    public string Especie { get; set; } = string.Empty;
    [MaxLength(60, ErrorMessage = "Raza admite maximo 60 caracteres.")]
    public string? Raza { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public decimal? Peso { get; set; }
    public bool Activa { get; set; }
}