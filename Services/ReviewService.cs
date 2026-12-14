using HotelSystem.Models;
using HotelSystem.Repositories;

namespace HotelSystem.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async Task<List<Review>> GetAllReviews()
    {
        return await _reviewRepository.GetAllReviews();
    }

    public async Task<Review?> GetReviewById(int id)
    {
        return await _reviewRepository.GetReviewById(id);
    }

    public async Task AddReview(Review review)
    {
        ValidateReview(review);
        await _reviewRepository.AddReview(review);
    }

    public async Task UpdateReview(Review review)
    {
        ValidateReview(review);
        await _reviewRepository.UpdateReview(review);
    }

    public async Task DeleteReview(int id)
    {
        await _reviewRepository.DeleteReview(id);
    }

    private void ValidateReview(Review review)
    {
        if (review.BookingId <= 0)
            throw new ArgumentException("Booking ID must be valid.");

        if (review.Rating < 1 || review.Rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        if (string.IsNullOrWhiteSpace(review.Comment))
            throw new ArgumentException("Comment cannot be empty.");
    }
}