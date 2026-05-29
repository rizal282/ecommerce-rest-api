using ModularCommerceApi.modules.category.controllers;

namespace ModularCommerceApi.modules.category.routes;

public static class CategoryRoutes
{
    public static RouteGroupBuilder MapCategoryRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories");

        group.MapGet("/", (CategoryController controller) => controller.GetSummary());

        return group;
    }
}
