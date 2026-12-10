using Application.Interfaces;
using Infrastructure.Clients;

namespace WebApi.Extensions;

internal static class CarbonIntensityExtensions
{
    public static IServiceCollection AddCarbonIntensityClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<ICarbonIntensityClient, CarbonIntensityClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["CarbonIntensityApi:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(configuration.GetValue<int>("CarbonIntensityApi:TimeoutSeconds"));
        });

        return services;
    }
}
