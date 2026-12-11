using System.Text.Json;

namespace backend_asp_template.Helpers.Middleware
{
    public class JwtUnauthorizedMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtUnauthorizedMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            await _next(context);

            if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
            {
                context.Response.ContentType = "application/json";

                var response = new
                {
                    code = 401,
                    message = "Please authenticate",
                    data = new { },
                    status = false
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }

}
