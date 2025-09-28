using System.Reflection;

using Microsoft.OpenApi.Models;

using VinlotteriApi.Infrastructure;
using VinlotteriApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton<ILotteryRepository, InMemoryLotteryRepository>();
builder.Services.AddScoped<ILotteryService, LotteryService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Vinlotteri API",
        Version = "v1",
        Description = "A lottery ticket management API"
    });

    // Include XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Configure Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Vinlotteri API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

// Configure routing
app.MapControllers();
app.Run();
