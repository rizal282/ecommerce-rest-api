using ModularCommerceApi.modules.product.controllers;
using ModularCommerceApi.modules.product.routes;
using ModularCommerceApi.modules.product.services;

namespace ModularCommerceApi.modules.product;

public static class ProductModule
{
    public static IServiceCollection AddProductModule(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ProductController>();

        return services;
    }

    public static IEndpointRouteBuilder MapProductModule(this IEndpointRouteBuilder app)
    {
        app.MapProductRoutes();

        return app;
    }
}
