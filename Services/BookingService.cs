
using HotelSystem.Models;
using HotelSystem.Repositories;

namespace HotelSystem.Services;

public class BookingService
{
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<List<Booking>> GetAllBookings()
    {
        return await _bookingRepository.GetAllBookings();
    }

    public async Task<Booking?> GetBookingById(int id)
    {
        return await _bookingRepository.GetBookingById(id);
    }

    public async Task AddBooking(Booking booking)
    {
        await _bookingRepository.AddBooking(booking);
    }

    public async Task UpdateBooking(Booking booking)
    {
        await _bookingRepository.UpdateBooking(booking);
    }

    public async Task DeleteBooking(int id)
    {
        await _bookingRepository.DeleteBooking(id);
    }
}