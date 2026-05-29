using ModularCommerceApi.modules.shipping.models;

namespace ModularCommerceApi.modules.shipping.services;

public sealed class ShippingService : IShippingService
{
    public ShippingSummary GetSummary()
    {
        return new ShippingSummary(
            "shipping",
            "Mengelola pengiriman, kurir, ongkir, dan tracking.",
            ["shipping rate", "shipment tracking", "delivery status"]);
    }
}
