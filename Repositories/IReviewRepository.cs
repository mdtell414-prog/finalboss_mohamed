using HotelSystem.Models;

namespace HotelSystem.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetAllReviews();
    Task<Review?> GetReviewById(int id);
    Task AddReview(Review review);
    Task UpdateReview(Review review);
    Task DeleteReview(int id);
}