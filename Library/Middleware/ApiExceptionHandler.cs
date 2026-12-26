using Library.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Library.Middleware;
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler( IProblemDetailsService problemDetailsService, ILogger<ApiExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int status;
        string title;

        switch (exception)
        {
            case NotFoundException:
                status = StatusCodes.Status404NotFound;
                title = "Resource Not Found";
                break;

            case ConflictException:
                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                break;

            default:
                _logger.LogError( exception, "An unexpected error occurred.");

                status = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
                break;
        }

        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{status}",
            Title = title,
            Status = status,
            Detail = exception.Message
        };

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        await _problemDetailsService.WriteAsync(
           new ProblemDetailsContext
           {
              HttpContext = httpContext,
              ProblemDetails = problem,
              Exception = exception
             });

        return true;
    }
}