using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.Dtos;

public class ConsultaDto
{
    public int? Id { get; set; }
    [Required(ErrorMessage = "Seleccione mascota.")]
    public int? MascotaId { get; set; }
    public DateTime? Fecha { get; set; }
    [Required(ErrorMessage = "Veterinario es obligatorio.")]
    [MaxLength(100, ErrorMessage = "Veterinario admite maximo 100 caracteres.")]
    public string Veterinario { get; set; } = string.Empty;
    [Required(ErrorMessage = "Diagnostico es obligatorio.")]
    public string Diagnostico { get; set; } = string.Empty;
    public string? Tratamiento { get; set; }
    public decimal? Costo { get; set; }
}