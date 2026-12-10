using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace WebApi.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            InvalidHoursException or InvalidReservationException => StatusCodes.Status400BadRequest,
            ExternalApiException => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };

        var message = exception switch
        {
            InvalidHoursException or InvalidReservationException => exception.Message,
            ExternalApiException => exception.Message,
            _ => "Internal server error"
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(new
        {
            success = false,
            error = message
        }, cancellationToken);

        return true;
    }
}
