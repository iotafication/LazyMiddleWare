LazyMiddleWare
A lightweight ASP.NET Core middleware library that provides structured base classes for creating before and after controller execution middleware.

Installation
Package Manager
bash
Install-Package LazyMiddleWare
.NET CLI
bash
dotnet add package LazyMiddleWare
Quick Start
1. Create Before Controller Middleware
csharp
using LazyMiddleWare.Middleware;
using Microsoft.AspNetCore.Http;

public class LoggingBeforeMiddleware : BeforeControllerMiddlewareBase
{
    private readonly ILogger<LoggingBeforeMiddleware> _logger;

    public LoggingBeforeMiddleware(RequestDelegate next, ILogger<LoggingBeforeMiddleware> logger) 
        : base(next)
    {
        _logger = logger;
    }

    protected override async Task InvokeBeforeAsync(HttpContext context)
    {
        _logger.LogInformation($"📥 Incoming Request: {context.Request.Method} {context.Request.Path}");
        context.Items["RequestStartTime"] = DateTime.UtcNow;
        await Task.CompletedTask;
    }
}
2. Create After Controller Middleware
csharp
using LazyMiddleWare.Middleware;
using Microsoft.AspNetCore.Http;

public class LoggingAfterMiddleware : AfterControllerMiddlewareBase
{
    private readonly ILogger<LoggingAfterMiddleware> _logger;

    public LoggingAfterMiddleware(RequestDelegate next, ILogger<LoggingAfterMiddleware> logger) 
        : base(next)
    {
        _logger = logger;
    }

    protected override async Task InvokeAfterAsync(HttpContext context)
    {
        var startTime = context.Items["RequestStartTime"] as DateTime?;
        var duration = startTime.HasValue 
            ? DateTime.UtcNow - startTime.Value 
            : TimeSpan.Zero;

        _logger.LogInformation($"📤 Outgoing Response: {context.Response.StatusCode} - Duration: {duration.TotalMilliseconds}ms");
        await Task.CompletedTask;
    }
}
3. Register in Program.cs
csharp
using LazyMiddleWare.ExtensionFunction;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();

// Register your custom middlewares
app.UseBeforeController<LoggingBeforeMiddleware>();
app.UseAfterController<LoggingAfterMiddleware>();

app.UseAuthorization();
app.MapControllers();
app.Run();
Features
🕒 Before Controller Middleware - Execute logic before controller actions

⏩ After Controller Middleware - Execute logic after controller actions

🎯 Strongly Typed - Generic extension methods for type-safe registration

🔧 Easy Integration - Simple setup with extension methods

📦 Lightweight - Minimal dependencies

License
MIT License

