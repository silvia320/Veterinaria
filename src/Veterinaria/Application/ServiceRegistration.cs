using Veterinaria.Application.Interfaces;
using Veterinaria.Application.Services;

namespace Veterinaria.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMascotaService, MascotaService>();
        services.AddScoped<IConsultaService, ConsultaService>();
        return services;
    }
}