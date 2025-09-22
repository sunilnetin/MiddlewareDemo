# 1st Demo to use Scope and Transient instance creation in Middleware
Demo to use Scope and Transient instance creation in Middlewarewhere you get to know all middleware are by default a singleton thats why if you creating a instance in constructor approach this will cause error because costructor of singleton class will execute once so, Scope and Transient instance time is low so this will failed.
To over come this issue you should use invoke/invokeAsyc method of middleware which is get call per instance and your sope and Transient will get for sort duration and dispose after this method.
```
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
```
    
    
#correct way to use it, here you will notice i've removed the Sope and Transient from constructor and used inside invokeAsyc method.
```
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
```

# 2nd Demo Custome Middleware for Global Exceptin Handling
The modern approach, enhanced in recent ASP.NET Core versions, combines a custom middleware with the built-in **IExceptionHandler** and **ProblemDetails** service.

If an unhandled exception is thrown in any downstream middleware, controller, or service, the execution jumps to the catch block in your exception middleware.

the **IMiddleware** interface to handle dependencies correctly and will contain the core try...catch logic.

In Program.cs, you must register your middleware as a transient service and place it early in the request pipeline using UseMiddleware
```
builder.Services.AddProblemDetails(); // Ensure ProblemDetails service is registered
builder.Services.AddTransient<GlobalExceptionMiddleware>(); // Register your custom middleware as transient
```


**#Note**: For production, you use app.UseMiddleware<GlobalExceptionMiddleware>() to catch and handle exceptions. In development, app.UseDeveloperExceptionPage() is used for more detailed error information. It's a best practice to only show production-safe error information to clients in production. 

```
 try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                // Log the exception for internal monitoring
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            }
```
The exception is propagated "up" the stack
If an unhandled exception is thrown at any point after your **await next(context) call** (e.g., in a downstream service, a controller, or even another middleware), the .NET runtime will propagate that exception.
The await keyword effectively "unwraps" the exception from the asynchronous operation and re-throws it at the point where await was called. 

```
// Check if the response has already started. If so, just re-throw.
                if (context.Response.HasStarted)
                {
                    throw;
                }
```

### The line of code if (context.Response.HasStarted) { throw; } is a critical safety check in an exception-handling middleware. It prevents a secondary exception from occurring and ensures the system behaves predictably when a response is already in progress.

**Architectural reasoning for the check**
1. The HTTP pipeline is a two-way street:
A request travels "downstream" through the pipeline, and the response travels "upstream". Once a piece of middleware or an endpoint writes any content to the response body, the response has "started". 
2. Headers are sent first:
An HTTP response sends its headers (including the status code and content type) before the body. Once the first chunk of the body is sent, the headers are locked and cannot be changed. 
3. The race condition:
Imagine a scenario where an endpoint starts writing a partial response and then throws an exception.
Your catch block receives the exception.
It then attempts to set the status code to 500 and write a new ProblemDetails response.
The framework detects that the response has already started (context.Response.HasStarted is true).
It immediately throws a new InvalidOperationException because you cannot change the headers of a response that has already begun. 
4. The purpose of if (context.Response.HasStarted) { throw; }:
This check is a defense mechanism to prevent the secondary InvalidOperationException from occurring inside your exception-handling logic.
It says: "If the response has already started and I can't write my nice, formatted error, then there's nothing more I can do. I should just let the exception propagate."
By re-throwing, the exception is passed back up the call stack to the server (e.g., Kestrel). The server will then handle it gracefully, for example, by closing the connection, as it can't guarantee a clean error response anyway. 

# 3rd Demo How to Create Custom Middleware in Azure Functions: A Step-by-Step Guide with .NET 8
<a> https://dev.to/codestreet/how-to-create-custom-middleware-in-azure-functions-a-step-by-step-guide-with-net-8-17gp </a>

![alt text](image.png)