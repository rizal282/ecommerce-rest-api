using ModularCommerceApi.modules.shipping.controllers;
using ModularCommerceApi.modules.shipping.routes;
using ModularCommerceApi.modules.shipping.services;

namespace ModularCommerceApi.modules.shipping;

public static class ShippingModule
{
    public static IServiceCollection AddShippingModule(this IServiceCollection services)
    {
        services.AddScoped<IShippingService, ShippingService>();
        services.AddScoped<ShippingController>();

        return services;
    }

    public static IEndpointRouteBuilder MapShippingModule(this IEndpointRouteBuilder app)
    {
        app.MapShippingRoutes();

        return app;
    }
}
