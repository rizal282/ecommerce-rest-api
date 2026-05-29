using ModularCommerceApi.modules.review.models;

namespace ModularCommerceApi.modules.review.services;

public interface IReviewService
{
    ReviewSummary GetSummary();
}
