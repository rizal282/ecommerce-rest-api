using ModularCommerceApi.modules.checkout.services;

namespace ModularCommerceApi.modules.checkout.controllers;

public sealed class CheckoutController
{
    private readonly ICheckoutService _service;

    public CheckoutController(ICheckoutService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
