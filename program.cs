var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello from TestWeb!");

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    server = Environment.MachineName
}));

app.Run();
