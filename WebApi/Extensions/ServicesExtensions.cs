using Application.Interfaces;
using Application.Services;

namespace WebApi.Extensions;

internal static class ServicesExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICarbonIntensityService, CarbonIntensityService>();
        services.AddScoped<UserService>();
        services.AddScoped<ReservationService>();
        services.AddScoped<ChargerService>();
        return services;
    }
}
