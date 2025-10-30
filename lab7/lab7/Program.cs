using lab7.Models;
using lab7.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Настройка Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Добавление сервисов
builder.Services.AddControllers();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Настройка конвейера HTTP запросов
app.UseHttpsRedirection();
app.UseAuthorization();

// Middleware для логирования запросов
app.Use(async (context, next) => {
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Starting request: {Method} {Path}", context.Request.Method, context.Request.Path);

    var startTime = DateTime.UtcNow;
    await next();

    var duration = DateTime.UtcNow - startTime;
    logger.LogInformation("Completed request: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms",
        context.Request.Method, context.Request.Path, context.Response.StatusCode, duration.TotalMilliseconds);
});

app.MapControllers();

app.Run();

