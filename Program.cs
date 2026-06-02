using ModularCommerceApi;
using ModularCommerceApi.infrastructure.error;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddAppModules(builder.Configuration);

var app = builder.Build();

app.MapAppModules();

app.Run();
