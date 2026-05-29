using ModularCommerceApi.modules.discount.models;

namespace ModularCommerceApi.modules.discount.services;

public sealed class DiscountService : IDiscountService
{
    public DiscountSummary GetSummary()
    {
        return new DiscountSummary(
            "discount",
            "Mengelola voucher, promo code, dan campaign diskon.",
            ["voucher", "promo code", "discount campaign"]);
    }
}
