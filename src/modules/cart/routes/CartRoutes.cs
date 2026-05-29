using ModularCommerceApi.modules.cart.controllers;

namespace ModularCommerceApi.modules.cart.routes;

public static class CartRoutes
{
    public static RouteGroupBuilder MapCartRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/carts");

        group.MapGet("/", (CartController controller) => controller.GetSummary());

        return group;
    }
}
