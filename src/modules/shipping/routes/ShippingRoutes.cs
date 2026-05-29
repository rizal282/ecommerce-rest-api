using ModularCommerceApi.modules.shipping.controllers;

namespace ModularCommerceApi.modules.shipping.routes;

public static class ShippingRoutes
{
    public static RouteGroupBuilder MapShippingRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/shipping");

        group.MapGet("/", (ShippingController controller) => controller.GetSummary());

        return group;
    }
}
