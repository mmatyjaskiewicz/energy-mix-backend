using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace WebApi.Extensions;

internal static class RateLimitingExtensions
{
    public const string AuthenticationPolicy = "authentication";
    public const string CarbonIntensityPolicy = "carbon-intensity";
    public const string ReservationWritePolicy = "reservation-write";

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("RateLimiting");
        var window = TimeSpan.FromSeconds(ReadPositive(settings, "WindowSeconds", 60));
        var authLimit = ReadPositive(settings, "AuthPermitLimit", 10);
        var carbonLimit = ReadPositive(settings, "CarbonPermitLimit", 60);
        var reservationLimit = ReadPositive(settings, "ReservationWritePermitLimit", 30);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };

            options.AddPolicy(AuthenticationPolicy, context => CreatePartition(ClientIp(context), authLimit, window));
            options.AddPolicy(CarbonIntensityPolicy, context => CreatePartition(ClientIp(context), carbonLimit, window));
            options.AddPolicy(ReservationWritePolicy, context =>
                CreatePartition(context.User.FindFirstValue("userId") ?? ClientIp(context), reservationLimit, window));
        });

        return services;
    }

    private static RateLimitPartition<string> CreatePartition(string key, int limit, TimeSpan window)
    {
        return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = window,
            QueueLimit = 0
        });
    }

    private static string ClientIp(HttpContext context) => context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static int ReadPositive(IConfigurationSection settings, string key, int defaultValue)
    {
        var value = settings.GetValue(key, defaultValue);
        if (value < 1) throw new InvalidOperationException($"{settings.Path}:{key} must be positive.");
        return value;
    }
}
