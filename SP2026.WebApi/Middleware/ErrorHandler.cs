using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace SP2026.WebApi.Middleware
{
    public class ErrorHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandler> _logger;
        public ErrorHandler(RequestDelegate next, ILogger<ErrorHandler> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (FluentValidation.ValidationException ex) // 400
            {
                _logger.LogError(ex, "Validation failed: {Message}", ex.Message);

                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";

                var errorResponse = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Validation failed",
                    Detail = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage))
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (KeyNotFoundException ex) // 404
            {
                _logger.LogError(ex, "The key you're looking for doesn't exist: {Message}", ex.Message);

                context.Response.StatusCode = 404;
                context.Response.ContentType = "application/json";

                var errorResponse = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Key not found",
                    Detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (UnauthorizedAccessException ex) // 401
            {
                _logger.LogError(ex, "You don't have acces to this implementation: {Message}", ex.Message);

                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var errorResponse = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Unauthorized",
                    Detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (InvalidOperationException ex) // 409
            {
                _logger.LogError(ex, "Invalid operation: {Message}", ex.Message);

                context.Response.StatusCode = 409;
                context.Response.ContentType = "application/json";

                var errorResponse = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Invalid operation",
                    Detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (Exception ex) // 500
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var errorResponse = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "Internal Server Error",
                    Detail = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
