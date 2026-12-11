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
                problem.Detail ??= problem is HttpValidationProblemDetails ? "Request validation failed." : problem.Title;
                problem.Extensions["success"] = false;
                problem.Extensions["error"] = problem.Detail;
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
}
