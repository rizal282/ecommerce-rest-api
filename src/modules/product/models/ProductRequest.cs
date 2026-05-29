using System.ComponentModel.DataAnnotations;

namespace ModularCommerceApi.modules.product.models;

public sealed class ProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999_999_999)]
    public decimal Price { get; set; }

    [Range(0, 1_000_000)]
    public int Stock { get; set; }
}
