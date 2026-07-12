namespace SpecimenCheckIn.API.MiddleWare
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            if (context.Request.Headers
                .TryGetValue("X-Lab-Id",
                    out var labId))
            {
                context.Items["LabId"] =
                    Convert.ToInt32(labId);
            }

            await _next(context);
        }
    }
}
