using ModularCommerceApi.modules.customer.controllers;

namespace ModularCommerceApi.modules.customer.routes;

public static class CustomerRoutes
{
    public static RouteGroupBuilder MapCustomerRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers");

        group.MapGet("/", (CustomerController controller) => controller.GetSummary());

        return group;
    }
}
