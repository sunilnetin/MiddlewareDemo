using MiddlewareExample.Middleware;
using MiddlewareExample.Services;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails(); // Ensure ProblemDetails service is registered
builder.Services.AddTransient<GlobalExceptionMiddleware>(); // Register your custom middleware as transient

builder.Services.AddScoped<IScopedService, GuidService>();
builder.Services.AddTransient<ITransientService, GuidService>();

//-------------------------------------------------------------------------------
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.UseMiddleware<GlobalExceptionMiddleware>();
    //app.UseSwagger();
    //app.UseSwaggerUI();
}
else
{
    // Use the custom middleware in production
    app.UseMiddleware<GlobalExceptionMiddleware>();
}

//app.UseMiddleware<IncorrectLifetimeMiddleware>(); // This will cause an exception // yes! got the run time error.if you comment this line it will work.
app.UseMiddleware<CorrectLifetimeMiddleware>(); //Correct middleware has run. Resolve above error.
/* Approach - 2.
// This endpoint will never be reached because the previous middleware
// has already handled the request and terminated the pipeline.
// In this case, you wouldn't use app.MapGet, but rather put your
// logic inside the middleware itself.
app.Run(async (HttpContext context) => {
    // This is an example of a terminating middleware
    await context.Response.WriteAsync("This is the end of the line. The pipeline is terminated.");
});

app.Run();
*/

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "Hello Sunil!");

app.Run();
