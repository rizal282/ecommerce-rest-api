using ModularCommerceApi.modules.checkout.models;

namespace ModularCommerceApi.modules.checkout.services;

public sealed class CheckoutService : ICheckoutService
{
    public CheckoutSummary GetSummary()
    {
        return new CheckoutSummary(
            "checkout",
            "Mengubah cart menjadi order dan memulai pembayaran.",
            ["validate cart", "create order", "start payment"]);
    }
}
