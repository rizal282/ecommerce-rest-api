using ModularCommerceApi.modules.cart.controllers;
using ModularCommerceApi.modules.cart.routes;
using ModularCommerceApi.modules.cart.services;

namespace ModularCommerceApi.modules.cart;

public static class CartModule
{
    public static IServiceCollection AddCartModule(this IServiceCollection services)
    {
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<CartController>();

        return services;
    }

    public static IEndpointRouteBuilder MapCartModule(this IEndpointRouteBuilder app)
    {
        app.MapCartRoutes();

        return app;
    }
}
