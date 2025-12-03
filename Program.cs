using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddRateLimiter(options => 
{
    // Configure a fixed window rate limiter
    options.AddFixedWindowLimiter(policyName: "fixed", limiterOptions => {
        limiterOptions.PermitLimit = 3; // Maximum 3 request
        limiterOptions.Window = TimeSpan.FromSeconds(10); //Per 10 seconds
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0; //No Queuing, Immediate response to 429
        limiterOptions.AutoReplenishment = true; //Key based on client IP address
    });

    //Configure custom option for Rate Limit Exceeded

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        var retryAfter = 10; // Default 10 seconds

        // Try to get retry after from metadata
        if(context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue))
        {
            retryAfter = (int)retryAfterValue.TotalSeconds;
        }

        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            Message = "Rate Limit Exceeded. Please try again later.",
            Details = "You are allowed to make 3 requests for every 10 seconds.",
            RetryAfter = retryAfter
        });
    };
});

var app = builder.Build();

//Use RateLimiter middleware
app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapGet("/hello", () =>
{
    return Results.Ok(new
    {
        Message = "Hello World!",
        Timestamp = DateTime.UtcNow,
        RequestId = Guid.NewGuid()
    });
})
.RequireRateLimiting("fixed");

//Add a simplpe root endpoint for testing

app.MapGet("/", () => "API is running. Try GET /hello endpoint");

app.Run();

