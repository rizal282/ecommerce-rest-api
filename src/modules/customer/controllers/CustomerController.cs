using ModularCommerceApi.modules.customer.services;

namespace ModularCommerceApi.modules.customer.controllers;

public sealed class CustomerController
{
    private readonly ICustomerService _service;

    public CustomerController(ICustomerService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
