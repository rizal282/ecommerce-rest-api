using ModularCommerceApi.modules.cart;
using ModularCommerceApi.modules.category;
using ModularCommerceApi.modules.checkout;
using ModularCommerceApi.modules.customer;
using ModularCommerceApi.infrastructure.cache;
using ModularCommerceApi.infrastructure.database;
using ModularCommerceApi.infrastructure.openapi;
using ModularCommerceApi.modules.discount;
using ModularCommerceApi.modules.inventory;
using ModularCommerceApi.modules.product;
using ModularCommerceApi.modules.review;
using ModularCommerceApi.modules.shipping;
using ModularCommerceApi.modules.security;

namespace ModularCommerceApi;

public static class AppModules
{
    public static IServiceCollection AddAppModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSwaggerModule();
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
        services.AddSecurityModule(configuration);

        return services;
    }

    public static WebApplication MapAppModules(this WebApplication app)
    {
        app.UseSwaggerModule();

        app.UseExceptionHandler();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseHttpsRedirection();

        app.MapProductModule();
        app.MapCustomerModule();
        app.MapCartModule();
        app.MapCheckoutModule();
        app.MapInventoryModule();
        app.MapShippingModule();
        app.MapCategoryModule();
        app.MapDiscountModule();
        app.MapReviewModule();
        app.MapSecurityModule();

        return app;
    }
}
