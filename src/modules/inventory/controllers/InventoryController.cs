using ModularCommerceApi.modules.inventory.services;

namespace ModularCommerceApi.modules.inventory.controllers;

public sealed class InventoryController
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
