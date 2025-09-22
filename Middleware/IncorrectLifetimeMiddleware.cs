
using MiddlewareExample.Services;
///
/// Middleware 1: Violating DI lifetime rules (Incorrect)
///This middleware will attempt to inject both a scoped and a transient service into its constructor. 
/// Because the middleware itself is a singleton (created at application startup), 
/// it will try to "capture" the shorter-lived services, leading to a runtime error.

namespace MiddlewareExample.Middleware;
public class IncorrectLifetimeMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IScopedService _scopedService;
    private readonly ITransientService _transientService;

    // This constructor violates DI lifetime rules
    public IncorrectLifetimeMiddleware(RequestDelegate next, IScopedService scopedService, ITransientService transientService)
    {
        _next = next;
        _scopedService = scopedService;
        _transientService = transientService;

        Console.WriteLine($"[Incorrect] Middleware initialized. Captured Scoped ID: {_scopedService.Id}, Transient ID: {_transientService.Id}");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await context.Response.WriteAsync("[Incorrect] This middleware will fail to run.\n");
    }
}