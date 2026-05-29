using ModularCommerceApi.modules.discount.controllers;
using ModularCommerceApi.modules.discount.routes;
using ModularCommerceApi.modules.discount.services;

namespace ModularCommerceApi.modules.discount;

public static class DiscountModule
{
    public static IServiceCollection AddDiscountModule(this IServiceCollection services)
    {
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<DiscountController>();

        return services;
    }

    public static IEndpointRouteBuilder MapDiscountModule(this IEndpointRouteBuilder app)
    {
        app.MapDiscountRoutes();

        return app;
    }
}
