using ModularCommerceApi.modules.product.controllers;
using ModularCommerceApi.modules.product.models;

namespace ModularCommerceApi.modules.product.routes;

public static class ProductRoutes
{
    public static RouteGroupBuilder MapProductRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", (ProductController controller) => controller.GetAll());
        group.MapGet("/{id:int}", (int id, ProductController controller) => controller.GetById(id));
        group.MapPost("/", (ProductRequest request, ProductController controller) => controller.Create(request));
        group.MapPut("/{id:int}", (int id, ProductRequest request, ProductController controller) => controller.Update(id, request));
        group.MapDelete("/{id:int}", (int id, ProductController controller) => controller.Delete(id));

        return group;
    }
}
