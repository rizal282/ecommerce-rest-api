namespace ModularCommerceApi.infrastructure.cache;

public static class CacheModule
{
    public static IServiceCollection AddCacheModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'Redis' belum dikonfigurasi.");
        }

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = connectionString;
            options.InstanceName = "ModularCommerceApi:";
        });

        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}
