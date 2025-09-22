using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;
namespace MiddlewareExample.Middleware;
public class GlobalExceptionMiddleware : IMiddleware
    {
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                // Log the exception for internal monitoring
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);

                // Check if the response has already started. If so, just re-throw.
                if (context.Response.HasStarted)
                {
                    throw;
                }

                // Create a standardized ProblemDetails response
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An internal server error occurred.",
                    Detail = "An unexpected error occurred while processing your request.",
                    Instance = context.Request.Path,
                    // Add a unique trace ID for easier correlation in logs
                    Extensions = { { "traceId", context.TraceIdentifier } }
                };
                
                // Customize the response based on the environment (e.g., add stack trace in development)
                if (context.RequestServices.GetService<IWebHostEnvironment>()?.IsDevelopment() == true)
                {
                    problemDetails.Extensions["exception"] = ex.ToString();
                }

                // Write the response
                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = problemDetails.Status.Value;
                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }
    }