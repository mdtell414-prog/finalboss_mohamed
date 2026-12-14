using HotelSystem.Models;

namespace HotelSystem.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllBookings();
    Task<Booking?> GetBookingById(int id);
    Task AddBooking(Booking booking);
    Task UpdateBooking(Booking booking);
    Task DeleteBooking(int id);
}