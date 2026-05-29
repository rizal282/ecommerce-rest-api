using Microsoft.EntityFrameworkCore;
using ModularCommerceApi.infrastructure.cache;
using ModularCommerceApi.infrastructure.database;
using ModularCommerceApi.modules.product.models;

namespace ModularCommerceApi.modules.product.services;

public sealed class ProductService : IProductService
{
    private const string ProductsCacheKey = "products:all";
    private static readonly TimeSpan ProductCacheExpiration = TimeSpan.FromMinutes(30);

    private readonly ICacheService _cacheService;
    private readonly AppDbContext _dbContext;

    public ProductService(AppDbContext dbContext, ICacheService cacheService)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyCollection<Product>> GetAllAsync()
    {
        var cachedProducts = await _cacheService.GetAsync<Product[]>(ProductsCacheKey);
        if (cachedProducts is not null)
        {
            return cachedProducts;
        }

        var products = await _dbContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Id)
            .ToArrayAsync();

        await _cacheService.SetAsync(ProductsCacheKey, products, ProductCacheExpiration);

        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var cacheKey = GetProductCacheKey(id);
        var cachedProduct = await _cacheService.GetAsync<Product>(cacheKey);
        if (cachedProduct is not null)
        {
            return cachedProduct;
        }

        var product = await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == id);

        if (product is not null)
        {
            await _cacheService.SetAsync(cacheKey, product, ProductCacheExpiration);
        }

        return product;
    }

    public async Task<Product> AddAsync(ProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Stock = request.Stock
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();
        await InvalidateProductCacheAsync(product.Id);

        return product;
    }

    public async Task<Product?> UpdateAsync(int id, ProductRequest request)
    {
        var product = await _dbContext.Products.FindAsync(id);
        if (product is null)
        {
            return null;
        }

        product.Name = request.Name.Trim();
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _dbContext.SaveChangesAsync();
        await InvalidateProductCacheAsync(product.Id);

        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _dbContext.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();
        await InvalidateProductCacheAsync(product.Id);

        return true;
    }

    private async Task InvalidateProductCacheAsync(int productId)
    {
        await _cacheService.RemoveAsync(ProductsCacheKey);
        await _cacheService.RemoveAsync(GetProductCacheKey(productId));
    }

    private static string GetProductCacheKey(int id)
    {
        return $"products:{id}";
    }
}
