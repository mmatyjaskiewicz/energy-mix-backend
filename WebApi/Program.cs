using Application.Interfaces;
using Application.Services;
using dotenv.net;
using Infrastructure;
using Infrastructure.Authentication;
using Infrastructure.Clients;
using WebApi.Exceptions;
using WebApi.Extensions;
using WebApi.Interfaces;
using WebApi.Repositories;
using WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi;

public class Program
{
    public static async Task Main(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (environment == "Development") DotEnv.Load(options: new DotEnvOptions(probeForEnv: true, overwriteExistingVars: false));

        var builder = WebApplication.CreateBuilder(args);
        
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!;
        
        builder.Services.AddControllers();
        builder.Services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new { success = false, error = "Request validation failed." }));
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddScoped<ICarbonIntensityService, CarbonIntensityService>();
        builder.Services.AddPersistence(builder.Configuration.GetConnectionString("DefaultConnection"));
        builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
        builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        builder.Services.AddScoped<UserService>();
        builder.Services.AddScoped<ReservationService>();
        builder.Services.AddScoped<ChargerService>();
        builder.Services.AddSingleton<TokenService>();
        builder.Services.AddJwtAuthentication(builder.Configuration);
        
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

        if (app.Environment.IsDevelopment())
        {
            await app.Services.InitializeDatabaseAsync();
        }
        
        app.UseHttpsRedirection();
        
        app.UseCors("AllowFrontend");
        
        app.UseExceptionHandler();

        app.UseAuthentication();
        app.UseAuthorization();
        
        app.MapControllers();
        
        app.MapGet("/", () => "Energy Mix API is running");
        
        await app.RunAsync();
    }
}
