using System.Diagnostics;

namespace MVC.CustomMiddlwares
{
    public class RequestTimingMiddlware
    {
        private readonly RequestDelegate _next;

        public RequestTimingMiddlware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            await _next(context);
            watch.Stop();
        }
    }
}
