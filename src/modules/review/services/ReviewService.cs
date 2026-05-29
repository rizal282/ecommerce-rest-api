using ModularCommerceApi.modules.review.models;

namespace ModularCommerceApi.modules.review.services;

public sealed class ReviewService : IReviewService
{
    public ReviewSummary GetSummary()
    {
        return new ReviewSummary(
            "review",
            "Mengelola rating dan ulasan produk.",
            ["product rating", "customer review", "review moderation"]);
    }
}
