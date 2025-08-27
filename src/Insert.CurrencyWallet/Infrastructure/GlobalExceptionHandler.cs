using Insert.CurrencyWallet.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Insert.CurrencyWallet.Infrastructure;

internal class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandler(ILoggerFactory loggerFactory, IHostEnvironment env)
    {
        _logger = loggerFactory.CreateLogger<GlobalExceptionHandler>();
        _env = env;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception occurred while processing request to {Path}", httpContext.Request.Path);

        var problemDetails = exception switch
        {
            DomainException de => new ProblemDetails()
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Domain Error",
                Detail = de.Message,
                Instance = httpContext.Request.Path
            },
            _ => new ProblemDetails()
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error",
                Instance = httpContext.Request.Path
            }
        };

        if (_env.IsDevelopment())
        {
            problemDetails.Title = exception.Message;
            problemDetails.Detail = exception.StackTrace;
        }

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
};