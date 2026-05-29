using ModularCommerceApi.modules.cart;
using ModularCommerceApi.modules.category;
using ModularCommerceApi.modules.checkout;
using ModularCommerceApi.modules.customer;
using ModularCommerceApi.infrastructure.cache;
using ModularCommerceApi.infrastructure.database;
using ModularCommerceApi.modules.discount;
using ModularCommerceApi.modules.inventory;
using ModularCommerceApi.modules.product;
using ModularCommerceApi.modules.review;
using ModularCommerceApi.modules.shipping;

namespace ModularCommerceApi;

public static class AppModules
{
    public static IServiceCollection AddAppModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabaseModule(configuration);
        services.AddCacheModule(configuration);
        services.AddProductModule();
        services.AddCustomerModule();
        services.AddCartModule();
        services.AddCheckoutModule();
        services.AddInventoryModule();
        services.AddShippingModule();
        services.AddCategoryModule();
        services.AddDiscountModule();
        services.AddReviewModule();

        return services;
    }

    public static IEndpointRouteBuilder MapAppModules(this IEndpointRouteBuilder app)
    {
        app.MapProductModule();
        app.MapCustomerModule();
        app.MapCartModule();
        app.MapCheckoutModule();
        app.MapInventoryModule();
        app.MapShippingModule();
        app.MapCategoryModule();
        app.MapDiscountModule();
        app.MapReviewModule();

        return app;
    }
}
