using ModularCommerceApi.modules.shipping.services;

namespace ModularCommerceApi.modules.shipping.controllers;

public sealed class ShippingController
{
    private readonly IShippingService _service;

    public ShippingController(IShippingService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
