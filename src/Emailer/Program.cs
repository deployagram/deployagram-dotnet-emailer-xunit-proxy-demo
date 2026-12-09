using Emailer;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/Emailer/email", (HttpRequest request, ILogger<Program> logger) => EmailHandler.HandleAsync(request, logger));

app.Run();
