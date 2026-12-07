using Microsoft.AspNetCore.Antiforgery;

namespace School.API.CustomMiddlewares
{
    public class CsrfValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAntiforgery _antiforgery;

        public CsrfValidationMiddleware(RequestDelegate next, IAntiforgery antiforgery)
        {
            _next = next;
            _antiforgery = antiforgery;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var method = context.Request.Method;

            if (HttpMethods.IsPost(method) || HttpMethods.IsPut(method) ||
                HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method))
            {
                var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

                var exempt =
                    path.EndsWith("/login") ||
                    path.EndsWith("/register") ||
                    path.EndsWith("/logout");

                if (!exempt)
                {
                    try
                    {
                        await _antiforgery.ValidateRequestAsync(context);
                    }
                    catch (AntiforgeryValidationException)
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(new { error = "Invalid CSRF token." });
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}