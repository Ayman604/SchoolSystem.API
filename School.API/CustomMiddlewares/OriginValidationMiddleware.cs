namespace School.API.CustomMiddlewares
{
    public sealed class OriginValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public OriginValidationMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            var method = context.Request.Method;

            var unsafeMethod =
                HttpMethods.IsPost(method) ||
                HttpMethods.IsPut(method) ||
                HttpMethods.IsPatch(method) ||
                HttpMethods.IsDelete(method);

            if (unsafeMethod)
            {
                var allowedOrigin =
                    _configuration["URLs:ClientURL"];

                var requestOrigin =
                    context.Request.Headers.Origin
                        .ToString();

                if (string.IsNullOrWhiteSpace(allowedOrigin) ||
                    !string.Equals(
                        requestOrigin,
                        allowedOrigin,
                        StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode =
                        StatusCodes.Status403Forbidden;

                    await context.Response.WriteAsJsonAsync(
                        new
                        {
                            error =
                                "Invalid request origin."
                        });

                    return;
                }
            }

            await _next(context);
        }
    }
    //public sealed class OriginValidationMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    private readonly IConfiguration _configuration;
    //    private static readonly HashSet<string>
    //        AllowedOrigins =
    //            new(StringComparer.OrdinalIgnoreCase)
    //            {
    //            "http://localhost:4200"
    //            };

    //    public OriginValidationMiddleware(
    //        RequestDelegate next, IConfiguration configuration)
    //    {
    //        _next = next;
    //        _configuration = configuration;
    //    }

    //    public async Task InvokeAsync(
    //        HttpContext context)
    //    {
    //        var method = context.Request.Method;

    //        var unsafeMethod =
    //            HttpMethods.IsPost(method) ||
    //            HttpMethods.IsPut(method) ||
    //            HttpMethods.IsPatch(method) ||
    //            HttpMethods.IsDelete(method);

    //        if (unsafeMethod)
    //        {
    //            var origin =
    //                context.Request.Headers.Origin.ToString();

    //            if (string.IsNullOrWhiteSpace(origin) ||
    //                !AllowedOrigins.Contains(origin))
    //            {
    //                context.Response.StatusCode =
    //                    StatusCodes.Status403Forbidden;

    //                await context.Response.WriteAsJsonAsync(
    //                    new
    //                    {
    //                        error =
    //                            "Invalid request origin."
    //                    });

    //                return;
    //            }
    //        }

    //        await _next(context);
    //    }
    //}
}
