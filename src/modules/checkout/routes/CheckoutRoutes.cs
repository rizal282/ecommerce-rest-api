using ModularCommerceApi.modules.checkout.controllers;

namespace ModularCommerceApi.modules.checkout.routes;

public static class CheckoutRoutes
{
    public static RouteGroupBuilder MapCheckoutRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/checkout");

        group.MapGet("/", (CheckoutController controller) => controller.GetSummary());

        return group;
    }
}
