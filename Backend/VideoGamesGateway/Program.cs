using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;
using VideoGamesGateway.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(builderContext =>
    {
        builderContext.AddRequestTransform(async transformContext =>
        {
            transformContext.ProxyRequest.Headers.Add("X-Forwarded-Host",
                transformContext.HttpContext.Request.Host.Value);
            transformContext.ProxyRequest.Headers.Add("X-Gateway-RequestId",
                transformContext.HttpContext.TraceIdentifier);
        });
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseGatewayLogging();

app.UseCors("AllowAll");

app.MapHealthChecks("/health");

app.MapGet("/", () => Results.Ok(new
{
    Service = "Video Games API Gateway",
    Status = "Running",
    Version = "1.0.0",
    Timestamp = DateTime.UtcNow,
    Environment = app.Environment.EnvironmentName,
    Routes = new object[]
    {
        new { Path = "/api/videogames/**", Backend = "VideoGamesAPI" },
        new { Path = "/api/auth/**", Backend = "VideoGamesAPI" },
        new { Path = "/health", Purpose = "Health Check" }
    }
}));

app.MapReverseProxy();

app.Run();
