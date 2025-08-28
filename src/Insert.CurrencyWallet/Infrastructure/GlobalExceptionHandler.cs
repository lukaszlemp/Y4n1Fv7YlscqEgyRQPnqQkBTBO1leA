using FluentValidation;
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
        _logger.LogError(exception, "Unhandled exception occurred while processing request to {path}", httpContext.Request.Path);

        var problemDetails = CreateProblemDetails(exception);
        problemDetails.Instance = httpContext.Request.Path;
        httpContext.Response.StatusCode = problemDetails.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private ProblemDetails CreateProblemDetails(Exception exception)
    {
        var problemDetails = exception switch
        {
            DomainException _ => new ProblemDetails()
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Domain Error",
            },
            ApplicationException _ => new ProblemDetails()
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Application Error",
            },
            EntityNotFoundException _ => new ProblemDetails()
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
            },
            ValidationException _ => new ProblemDetails()
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
            },
            _ => new ProblemDetails()
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error",
            }
        };

        problemDetails.Detail = exception.Message;

        if (_env.IsDevelopment()) //overwrite details in development environment
        {
            problemDetails.Title = exception.Message;
            problemDetails.Detail = exception.StackTrace;
        }
   
        return problemDetails;
    }
};