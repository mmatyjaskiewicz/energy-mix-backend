using Infrastructure;
using FluentValidation;
using WebApi.DTOs.Requests;
using WebApi.Validators;

namespace WebApi.Extensions;

internal static class ApplicationModulesExtensions
{
    public static IServiceCollection AddApplicationModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddExceptionHandling();
        services.AddApiRateLimiting(configuration);
        services.AddServices();
        services.AddInfrastructure(configuration.GetConnectionString("DefaultConnection"));
        services.AddJwtAuthentication(configuration);
        services.AddCarbonIntensityClient(configuration);
        services.AddCorsConfiguration(configuration);
        return services;
    }
}
