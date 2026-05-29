using ModularCommerceApi.modules.review.services;

namespace ModularCommerceApi.modules.review.controllers;

public sealed class ReviewController
{
    private readonly IReviewService _service;

    public ReviewController(IReviewService service)
    {
        _service = service;
    }

    public IResult GetSummary()
    {
        return Results.Ok(_service.GetSummary());
    }
}
