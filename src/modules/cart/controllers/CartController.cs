using ModularCommerceApi.modules.cart.services;

namespace ModularCommerceApi.modules.cart.controllers;

public sealed class CartController
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
