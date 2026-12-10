using Application.Interfaces;
using Application.Services;
using Infrastructure;
using Infrastructure.Authentication;
using Infrastructure.Clients;

namespace WebApi.Extensions;

internal static class ServicesExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICarbonIntensityService, CarbonIntensityService>();
        services.AddPersistence(configuration.GetConnectionString("DefaultConnection"));
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<UserService>();
        services.AddScoped<ReservationService>();
        services.AddScoped<ChargerService>();
        services.AddSingleton<TokenService>();
        services.AddJwtAuthentication(configuration);

        services.AddHttpClient<ICarbonIntensityClient, CarbonIntensityClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["CarbonIntensityApi:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(configuration.GetValue<int>("CarbonIntensityApi:TimeoutSeconds"));
        });

        return services;
    }
}
