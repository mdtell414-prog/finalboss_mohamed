using HotelSystem.Models;

namespace HotelSystem.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllBookings();
    Task<Booking?> GetBookingById(int id);
    Task AddBooking(Booking booking);
    Task UpdateBooking(Booking booking);
    Task<bool> IsRoomAvailable(int roomId, DateTime checkInDate, DateTime checkOutDate, int? excludeBookingId = null);
    Task DeleteBooking(int id);
}