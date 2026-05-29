using ModularCommerceApi.modules.checkout.models;

namespace ModularCommerceApi.modules.checkout.services;

public interface ICheckoutService
{
    CheckoutSummary GetSummary();
}
