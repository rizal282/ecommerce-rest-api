using ModularCommerceApi.modules.category.services;

namespace ModularCommerceApi.modules.category.controllers;

public sealed class CategoryController
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
