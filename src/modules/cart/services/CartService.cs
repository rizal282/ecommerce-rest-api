using ModularCommerceApi.modules.cart.models;

namespace ModularCommerceApi.modules.cart.services;

public sealed class CartService : ICartService
{
    public CartSummary GetSummary()
    {
        return new CartSummary(
            "cart",
            "Mengelola keranjang belanja sebelum checkout.",
            ["add item", "update quantity", "remove item"]);
    }
}
