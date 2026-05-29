using ModularCommerceApi.modules.discount.models;

namespace ModularCommerceApi.modules.discount.services;

public interface IDiscountService
{
    DiscountSummary GetSummary();
}
