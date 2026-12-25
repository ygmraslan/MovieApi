using Microsoft.AspNetCore.Diagnostics;
using MovieApi.Application.Exceptions;

namespace MovieApi.WebApi.Middlewares;

/// <summary>Turns the exceptions of the application layer into matching HTTP answers.</summary>
public class ApplicationExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int? statusCode = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            BadRequestException => StatusCodes.Status400BadRequest,
            ConflictException => StatusCodes.Status409Conflict,
            _ => null
        };
        if (statusCode is null) return false;

        httpContext.Response.StatusCode = statusCode.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Status = statusCode, Detail = exception.Message }
        });
    }
}
