using ModularCommerceApi.modules.product.models;

namespace ModularCommerceApi.modules.product.services;

public interface IProductService
{
    Task<IReadOnlyCollection<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(ProductRequest request);
    Task<Product?> UpdateAsync(int id, ProductRequest request);
    Task<bool> DeleteAsync(int id);
}
