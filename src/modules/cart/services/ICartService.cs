using ModularCommerceApi.modules.cart.models;

namespace ModularCommerceApi.modules.cart.services;

public interface ICartService
{
    CartSummary GetSummary();
}
