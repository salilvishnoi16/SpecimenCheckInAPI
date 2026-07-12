using System.Text.Json;
using SpecimenCheckIn.Business.Exceptions;

namespace SpecimenCheckIn.API.MiddleWare
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                await WriteProblem(
                    context,
                    StatusCodes.Status404NotFound,
                    "Not Found",
                    ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                await WriteProblem(
                    context,
                    StatusCodes.Status409Conflict,
                    "Business Rule Violation",
                    ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception for {Path}",
                    context.Request.Path);

                await WriteProblem(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred.");
            }
        }

        private static async Task WriteProblem(
            HttpContext context,
            int status,
            string title,
            string detail)
        {
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = status;

            var payload = new
            {
                type = $"https://httpstatuses.io/{status}",
                title,
                status,
                detail,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(payload));
        }
    }
}
