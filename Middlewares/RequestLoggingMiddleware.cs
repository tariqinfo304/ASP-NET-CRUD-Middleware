using System.Diagnostics;

namespace UserApi.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine($"➡️  Incoming Request: {context.Request.Method} {context.Request.Path}");

            await _next(context);  // Pass control to next middleware (controller, etc.)

            stopwatch.Stop();
            Console.WriteLine($"⬅️  Response: {context.Response.StatusCode} ({stopwatch.ElapsedMilliseconds} ms)");
        }
    }

    // Extension method to register easily
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
