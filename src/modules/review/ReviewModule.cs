using ModularCommerceApi.modules.review.controllers;
using ModularCommerceApi.modules.review.routes;
using ModularCommerceApi.modules.review.services;

namespace ModularCommerceApi.modules.review;

public static class ReviewModule
{
    public static IServiceCollection AddReviewModule(this IServiceCollection services)
    {
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<ReviewController>();

        return services;
    }

    public static IEndpointRouteBuilder MapReviewModule(this IEndpointRouteBuilder app)
    {
        app.MapReviewRoutes();

        return app;
    }
}
