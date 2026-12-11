using Microsoft.AspNetCore.WebUtilities;
using WebApi.Exceptions;

namespace WebApi.Extensions;

internal static class ExceptionHandlingExtensions
{
    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                var problem = context.ProblemDetails;
                problem.Title ??= ReasonPhrases.GetReasonPhrase(problem.Status ?? context.HttpContext.Response.StatusCode);
                problem.Detail ??= problem switch
                {
                    HttpValidationProblemDetails => "Request validation failed.",
                    { Status: StatusCodes.Status429TooManyRequests } => "Too many requests. Please try again later.",
                    _ => problem.Title
                };
                problem.Extensions["success"] = false;
                problem.Extensions["error"] = problem.Detail;
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
}
