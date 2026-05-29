using ModularCommerceApi.modules.review.controllers;

namespace ModularCommerceApi.modules.review.routes;

public static class ReviewRoutes
{
    public static RouteGroupBuilder MapReviewRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reviews");

        group.MapGet("/", (ReviewController controller) => controller.GetSummary());

        return group;
    }
}
