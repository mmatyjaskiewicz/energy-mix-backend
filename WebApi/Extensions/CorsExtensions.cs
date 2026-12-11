using Microsoft.Net.Http.Headers;

namespace WebApi.Extensions;

internal static class CorsExtensions
{
    public const string AllowFrontendPolicy = "AllowFrontend";

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!;

        services.AddCors(options =>
        {
            options.AddPolicy(AllowFrontendPolicy, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithExposedHeaders(HeaderNames.RetryAfter)
                    .AllowCredentials();
            });
        });

        return services;
    }
}
