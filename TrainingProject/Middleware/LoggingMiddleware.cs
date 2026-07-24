using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TrainingProject.Controllers;
using TrainingProject.Data;

namespace TrainingProject.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopWatch = Stopwatch.StartNew();
            _logger.LogInformation("Request Start " + context.Request.Method + " Path " + context.Request.Path);

            await _next(context);

            stopWatch.Stop();

            _logger.LogInformation("Request completed, Total time taken " + stopWatch.ElapsedMilliseconds + " ms");
        }
    }
}