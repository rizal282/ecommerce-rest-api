using ModularCommerceApi.modules.product.models;
using ModularCommerceApi.modules.product.services;

namespace ModularCommerceApi.modules.product.controllers;

public sealed class ProductController
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    public async Task<IResult> GetAll()
    {
        return Results.Ok(await _service.GetAllAsync());
    }

    public async Task<IResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        return product is null ? Results.NotFound() : Results.Ok(product);
    }

    public async Task<IResult> Create(ProductRequest request)
    {
        var product = await _service.AddAsync(request);
        return Results.Created($"/api/products/{product.Id}", product);
    }

    public async Task<IResult> Update(int id, ProductRequest request)
    {
        var product = await _service.UpdateAsync(id, request);
        return product is null ? Results.NotFound() : Results.Ok(product);
    }

    public async Task<IResult> Delete(int id)
    {
        return await _service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
    }
}
