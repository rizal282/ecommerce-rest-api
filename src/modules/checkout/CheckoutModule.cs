using ModularCommerceApi.modules.checkout.controllers;
using ModularCommerceApi.modules.checkout.routes;
using ModularCommerceApi.modules.checkout.services;

namespace ModularCommerceApi.modules.checkout;

public static class CheckoutModule
{
    public static IServiceCollection AddCheckoutModule(this IServiceCollection services)
    {
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<CheckoutController>();

        return services;
    }

    public static IEndpointRouteBuilder MapCheckoutModule(this IEndpointRouteBuilder app)
    {
        app.MapCheckoutRoutes();

        return app;
    }
}
