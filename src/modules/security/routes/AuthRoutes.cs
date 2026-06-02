using Microsoft.AspNetCore.Mvc;
using ModularCommerceApi.modules.security.controllers;
using ModularCommerceApi.modules.security.models;

namespace ModularCommerceApi.modules.security.routes;

public static class AuthRoutes
{
    public static IEndpointRouteBuilder MapAuthRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Security");

        group.MapPost("/register", ([FromServices] AuthController controller, [FromBody] RegisterRequest request) => controller.Register(request));
        group.MapPost("/login", ([FromServices] AuthController controller, [FromBody] LoginRequest request) => controller.Login(request));
        group.MapPost("/logout", ([FromServices] AuthController controller) => controller.Logout());
        group.MapPost("/change-password", ([FromServices] AuthController controller, [FromBody] ChangePasswordRequest request) => controller.ChangePassword(request));
        group.MapGet("/", ([FromServices] AuthController controller) => controller.GetInfo()).ExcludeFromDescription();

        return app;
    }
}