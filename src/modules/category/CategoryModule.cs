using ModularCommerceApi.modules.category.controllers;
using ModularCommerceApi.modules.category.routes;
using ModularCommerceApi.modules.category.services;

namespace ModularCommerceApi.modules.category;

public static class CategoryModule
{
    public static IServiceCollection AddCategoryModule(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<CategoryController>();

        return services;
    }

    public static IEndpointRouteBuilder MapCategoryModule(this IEndpointRouteBuilder app)
    {
        app.MapCategoryRoutes();

        return app;
    }
}
