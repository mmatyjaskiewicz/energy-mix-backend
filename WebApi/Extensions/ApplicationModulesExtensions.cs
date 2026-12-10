using Microsoft.AspNetCore.Mvc;

namespace WebApi.Extensions;

internal static class ApplicationModulesExtensions
{
    public static IServiceCollection AddApplicationModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new { success = false, error = "Request validation failed." }));
        services.AddExceptionHandling();
        services.AddServices(configuration);
        services.AddCorsConfiguration(configuration);
        return services;
    }
}
