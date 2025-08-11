var builder = WebApplication.CreateBuilder(args);

// Optional: basic logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

app.MapGet("/", () => "Hello from ASP.NET Core on IIS!");

app.Run();
