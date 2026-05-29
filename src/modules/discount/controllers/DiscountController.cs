using ModularCommerceApi.modules.discount.services;

namespace ModularCommerceApi.modules.discount.controllers;

public sealed class DiscountController
{
    private readonly IDiscountService _service;

    public DiscountController(IDiscountService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
