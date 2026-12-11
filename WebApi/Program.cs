using dotenv.net;
using Infrastructure.Extensions;
using WebApi.Extensions;

namespace WebApi;

public class Program
{
    public static async Task Main(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (environment == "Development") DotEnv.Load(options: new DotEnvOptions(probeForEnv: true, overwriteExistingVars: false));

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddApplicationModules(builder.Configuration);

        var app = builder.Build();
        if (app.Environment.IsDevelopment()) await app.Services.InitializeDatabaseAsync();

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(CorsExtensions.AllowFrontendPolicy);
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapControllers();
        app.MapGet("/", () => "Energy Mix API is running");

        await app.RunAsync();
    }
}
