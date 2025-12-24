var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/hello/{name}", (string name) => $"Hello, {name}!");

app.MapGet("/api/time", () => new { currentTime = DateTime.Now });

app.MapPost("/api/echo", (EchoRequest request) => new { message = $"You said: {request.Message}" });

app.Run();

record EchoRequest(string Message);
