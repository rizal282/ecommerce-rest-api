using ModularCommerceApi.modules.inventory.controllers;

namespace ModularCommerceApi.modules.inventory.routes;

public static class InventoryRoutes
{
    public static RouteGroupBuilder MapInventoryRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory");

        group.MapGet("/", (InventoryController controller) => controller.GetSummary());

        return group;
    }
}
