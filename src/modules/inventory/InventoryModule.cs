using ModularCommerceApi.modules.inventory.controllers;
using ModularCommerceApi.modules.inventory.routes;
using ModularCommerceApi.modules.inventory.services;

namespace ModularCommerceApi.modules.inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<InventoryController>();

        return services;
    }

    public static IEndpointRouteBuilder MapInventoryModule(this IEndpointRouteBuilder app)
    {
        app.MapInventoryRoutes();

        return app;
    }
}
