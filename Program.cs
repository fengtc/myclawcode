var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new
{
    name = "myclawcode",
    message = "ASP.NET Core Web API project initialized successfully.",
    endpoints = new[] { "/health" }
}))
.WithName("Root")
.WithTags("System");

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    timestamp = DateTime.UtcNow
}))
.WithName("Health")
.WithTags("System");

app.Run();
