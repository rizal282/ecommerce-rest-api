using ModularCommerceApi.modules.customer.controllers;
using ModularCommerceApi.modules.customer.routes;
using ModularCommerceApi.modules.customer.services;

namespace ModularCommerceApi.modules.customer;

public static class CustomerModule
{
    public static IServiceCollection AddCustomerModule(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<CustomerController>();

        return services;
    }

    public static IEndpointRouteBuilder MapCustomerModule(this IEndpointRouteBuilder app)
    {
        app.MapCustomerRoutes();

        return app;
    }
}
