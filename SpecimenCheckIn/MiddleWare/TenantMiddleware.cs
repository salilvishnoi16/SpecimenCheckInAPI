namespace SpecimenCheckIn.API.MiddleWare
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            // Only enforce tenant context on API routes.
            if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue("X-Lab-Id", out var raw)
                || !int.TryParse(raw, out var labId)
                || labId <= 0)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsync(
                    "{\"title\":\"Missing tenant\",\"status\":401," +
                    "\"detail\":\"A valid X-Lab-Id header is required.\"}");
                return;
            }

            context.Items["LabId"] = labId;
            await _next(context);
        }
    }
}
