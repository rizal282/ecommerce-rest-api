using ModularCommerceApi.modules.category.models;

namespace ModularCommerceApi.modules.category.services;

public sealed class CategoryService : ICategoryService
{
    public CategorySummary GetSummary()
    {
        return new CategorySummary(
            "category",
            "Mengelola kategori dan pengelompokan produk.",
            ["category tree", "product grouping", "category status"]);
    }
}
