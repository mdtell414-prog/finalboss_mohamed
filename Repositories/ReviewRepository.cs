using HotelSystem.Database;
using HotelSystem.Models;
using MySqlConnector;

namespace HotelSystem.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly DatabaseConnection _database;

    public ReviewRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public async Task<List<Review>> GetAllReviews()
    {
        var reviews = new List<Review>();

        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"SELECT 
        id, 
        booking_id, 
        rating, 
        comment, 
        review_date
        FROM Review";

        using var command = new MySqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            reviews.Add(new Review
            {
                Id = reader.GetInt32("id"),
                BookingId = reader.GetInt32("booking_id"),
                Rating = reader.GetInt32("rating"),
                Comment = reader.GetString("comment"),
                ReviewDate = reader.GetDateTime("review_date")
            });
        }

        return reviews;
    }

    public async Task<Review?> GetReviewById(int id)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"SELECT 
        id, 
        booking_id, 
        rating, 
        comment, 
        review_date 
        FROM Review WHERE id = @id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Review
            {
                Id = reader.GetInt32("id"),
                BookingId = reader.GetInt32("booking_id"),
                Rating = reader.GetInt32("rating"),
                Comment = reader.GetString("comment"),
                ReviewDate = reader.GetDateTime("review_date")
            };

        }

        return null;
    }
    public async Task AddReview(Review review)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"INSERT INTO Review (booking_id, rating, comment, review_date) VALUES (@bookingId, @rating, @comment, @reviewDate)";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@bookingId", review.BookingId);
        command.Parameters.AddWithValue("@rating", review.Rating);
        command.Parameters.AddWithValue("@comment", review.Comment);
        command.Parameters.AddWithValue("@reviewDate", review.ReviewDate);

        await command.ExecuteNonQueryAsync();
    }
    public async Task UpdateReview(Review review)
    {
        using var connection = _database.GetConnection();

        await connection.OpenAsync();

        const string query = @"UPDATE Review SET rating = @rating, comment = @comment, review_date = @reviewDate WHERE id = @id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@rating", review.Rating);
        command.Parameters.AddWithValue("@comment", review.Comment);
        command.Parameters.AddWithValue("@reviewDate", review.ReviewDate);
        command.Parameters.AddWithValue("@id", review.Id);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteReview(int id)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();
        const string query = "DELETE FROM Review WHERE id = @id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);

        await command.ExecuteNonQueryAsync();
    }
}