namespace Veterinaria.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) Create(string username);
}