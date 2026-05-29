using ModularCommerceApi.modules.shipping.models;

namespace ModularCommerceApi.modules.shipping.services;

public interface IShippingService
{
    ShippingSummary GetSummary();
}
