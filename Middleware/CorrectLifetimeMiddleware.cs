
//This middleware demonstrates the correct way to inject dependencies with different lifetimes. 
//Singleton dependencies are injected via the constructor, 
//while scoped and transient services are injected into the InvokeAsync method.

using MiddlewareExample.Services;

///
/// Middleware 2: Correcting the DI lifetime issue (Correct)
namespace MiddlewareExample.Middleware;
public class CorrectLifetimeMiddleware
{
    private readonly RequestDelegate _next;
    // Singleton dependencies can be safely injected here
    // For example, an ILogger instance
    private readonly ILogger<CorrectLifetimeMiddleware> _logger;

    public CorrectLifetimeMiddleware(RequestDelegate next, ILogger<CorrectLifetimeMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _logger.LogInformation("[Correct] Middleware initialized once.");
    }

    public async Task InvokeAsync(HttpContext context, IScopedService scopedService, ITransientService transientService)
    {
        _logger.LogInformation("[Correct] Request received. Scoped ID: {ScopedId}, Transient ID: {TransientId}",
            scopedService.Id, transientService.Id);

        /* Approach -1.
        // This is not standard practice for logging middleware but shows
        // you can modify the response AFTER the pipeline has finished, if the headers
        // have not yet been sent. For this example, let's keep it clean.
        // The endpoint has already finished, so no need to write again.
        await context.Response.WriteAsync($"[Correct] Request Handled.\nScoped Service ID: {scopedService.Id}\nTransient Service ID: {transientService.Id}\n");
        */

        await _next(context);
    }
}