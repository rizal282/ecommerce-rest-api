using ModularCommerceApi.modules.discount.controllers;

namespace ModularCommerceApi.modules.discount.routes;

public static class DiscountRoutes
{
    public static RouteGroupBuilder MapDiscountRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/discounts");

        group.MapGet("/", (DiscountController controller) => controller.GetSummary());

        return group;
    }
}
