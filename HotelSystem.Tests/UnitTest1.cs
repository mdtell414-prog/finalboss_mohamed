using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;
using Xunit;

namespace HotelSystem.Tests;

public class ReviewServiceTests
{
    [Fact]
    public async Task AddReview_WithInvalidRating_ThrowsArgumentException()
    {
        var repository = new FakeReviewRepository();
        var service = new ReviewService(repository);

        var review = new Review
        {
            BookingId = 1,
            Rating = 6,
            Comment = "Good service",
            ReviewDate = DateTime.Today
        };

        await Assert.ThrowsAsync<ArgumentException>(
        () => service.AddReview(review));
    }

    [Fact]
    public async Task AddReview_WithEmptyComment_ThrowsArgumentException()
    {
        var repository = new FakeReviewRepository();
        var service = new ReviewService(repository);

        var review = new Review
        {
            BookingId = 1,
            Rating = 5,
            Comment = "",
            ReviewDate = DateTime.Today
        };

        await Assert.ThrowsAsync<ArgumentException>(
        () => service.AddReview(review));
    }
}

public class FakeReviewRepository : IReviewRepository
{
    public Task<List<Review>> GetAllReviews()
    => Task.FromResult(new List<Review>());
    public Task<Review?> GetReviewById(int id)
    => Task.FromResult<Review?>(null);
    public Task AddReview(Review review)
    => Task.CompletedTask;
    public Task UpdateReview(Review review)
    => Task.CompletedTask;
    public Task DeleteReview(int id)
    => Task.CompletedTask;
}