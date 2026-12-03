using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Project1.Exceptions;

namespace Project1.Infrastructure
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly IHostEnvironment _env;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IProblemDetailsService problemDetailsService,
            IHostEnvironment env)
        {
            _logger = logger;
            _problemDetailsService = problemDetailsService;
            _env = env;
        }
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred on {Method} {Path}. Message: {Message}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                exception.Message);

            var (statusCode, title, detail) = exception switch
            {
                NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                notFoundEx.Message),

                BadRequestException badReqEx => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                badReqEx.Message),

                UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "You are not authorized to access this resource."),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    _env.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error ocurred. please try again later.")
            };
            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };
            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            });
        }
    }
}
