using ModularCommerceApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppModules(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapAppModules();

app.Run();
