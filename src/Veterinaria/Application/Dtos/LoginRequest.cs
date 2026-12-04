using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "Usuario es obligatorio.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Clave es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}