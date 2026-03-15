using Microsoft.EntityFrameworkCore;
using myclawcode.Data;
using myclawcode.Services;

var builder = WebApplication.CreateBuilder(args);
var appVersion = builder.Configuration["App:Version"] ?? "unknown";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=myclawcode.db"));
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new
{
    name = "myclawcode",
    message = "ASP.NET Core Web API project initialized successfully.",
    endpoints = new[] { "/health", "/api/orders" }
}))
.WithName("Root")
.WithTags("System");

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    version = appVersion,
    timestamp = DateTime.UtcNow
}))
.WithName("Health")
.WithTags("System");

app.MapControllers();

app.Run();
