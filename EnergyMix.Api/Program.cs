using EnergyMix.Api.Clients;
using EnergyMix.Api.Exceptions;
using EnergyMix.Api.Interfaces;
using EnergyMix.Api.Services;

namespace EnergyMix.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!;
        
        builder.Services.AddControllers();
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddScoped<ICarbonIntensityService, CarbonIntensityService>();
        
        builder.Services.AddHttpClient<ICarbonIntensityClient, CarbonIntensityClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["CarbonIntensityApi:BaseUrl"]!);

            client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("CarbonIntensityApi:TimeoutSeconds"));
        });
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
        
        var app = builder.Build();
        
        app.UseHttpsRedirection();
        
        app.UseCors("AllowFrontend");
        
        app.UseExceptionHandler();

        app.UseAuthorization();
        
        app.MapControllers();
        
        app.MapGet("/", () => "Energy Mix API is running");
        
        app.Run();
    }
}