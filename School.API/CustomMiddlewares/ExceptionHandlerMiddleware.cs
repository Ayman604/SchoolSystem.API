using Microsoft.AspNetCore.Mvc;
using School.Services.Exceptions;

namespace School.API.CustomMiddlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(
            RequestDelegate requestDelegate,
            ILogger<ExceptionHandlerMiddleware> logger
            )
        {
            _next = requestDelegate;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next.Invoke(httpContext);
                if (
                    httpContext.Response.StatusCode == StatusCodes.Status404NotFound
                    && !httpContext.Response.HasStarted
                )
                {
                    var problem = new ProblemDetails()
                    {
                        Title = "Error while processing HTTP Request -End Point Not found",
                        Status = StatusCodes.Status404NotFound,
                        Detail = $"Endpoint {httpContext.Request.Path} not found",
                        Instance = httpContext.Request.Path,
                    };
                    await httpContext.Response.WriteAsJsonAsync(problem);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Something went wrong");
                var problem = new ProblemDetails()
                {
                    Title = "",
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _ => StatusCodes.Status500InternalServerError,
                    }
                };

                httpContext.Response.StatusCode = problem.Status.Value;
                await httpContext.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
