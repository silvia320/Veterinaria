using Veterinaria.Application.Dtos;

namespace Veterinaria.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
}