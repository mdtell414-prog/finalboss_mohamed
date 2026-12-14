
using HotelSystem.Models;
using HotelSystem.Repositories;

namespace HotelSystem.Services;

public class BookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly RoomService _roomService;

    public BookingService(IBookingRepository bookingRepository, RoomService roomService)
    {
        _bookingRepository = bookingRepository;
        _roomService = roomService;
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
        ValidateBooking(booking);

        var room = await _roomService.GetRoomById(booking.RoomId);

        if (room == null)
            throw new InvalidOperationException("Room does not exist.");

        if (!room.IsActive)
            throw new InvalidOperationException("Room is not active.");

        if (booking.NumberOfGuests > room.Capacity)
            throw new InvalidOperationException("Number of guests exceeds room capacity.");

        bool isAvailable = await _bookingRepository.IsRoomAvailable(
        booking.RoomId,
        booking.CheckInDate,
        booking.CheckOutDate);

        if (!isAvailable)
            throw new InvalidOperationException("Room is not available for the selected dates.");

        await _bookingRepository.AddBooking(booking);
    }

    public async Task UpdateBooking(Booking booking)
    {
        ValidateBooking(booking);

        var room = await _roomService.GetRoomById(booking.RoomId);

        if (room == null)
            throw new InvalidOperationException("Room does not exist.");

        if (!room.IsActive)
            throw new InvalidOperationException("Room is not active.");

        if (booking.NumberOfGuests > room.Capacity)
            throw new InvalidOperationException("Number of guests exceeds room capacity.");

        bool isAvailable = await _bookingRepository.IsRoomAvailable(
        booking.RoomId,
        booking.CheckInDate,
        booking.CheckOutDate,
        booking.Id);

        if (!isAvailable)
            throw new InvalidOperationException("Room is not available for the selected dates.");

        await _bookingRepository.UpdateBooking(booking);
    }

    public async Task CheckInBooking(int id)
    {
        var booking = await _bookingRepository.GetBookingById(id);

        if (booking == null)
            throw new InvalidOperationException("Booking does not exist.");

        if (booking.Status != "Confirmed")
            throw new InvalidOperationException("Only confirmed bookings can be checked in.");

        booking.Status = "CheckedIn";
        await _bookingRepository.UpdateBooking(booking);
    }
    public async Task CheckOutBooking(int id)
    {
        var booking = await _bookingRepository.GetBookingById(id);
        if (booking == null)
            throw new InvalidOperationException("Booking does not exist.");

        if (booking.Status != "CheckedIn")
            throw new InvalidOperationException("Only checked-in bookings can be checked out.");

        booking.Status = "Completed";
        await _bookingRepository.UpdateBooking(booking);
    }

    public async Task DeleteBooking(int id)
    {
        await _bookingRepository.DeleteBooking(id);
    }

    private void ValidateBooking(Booking booking)
    {
        if (booking.CustomerId <= 0 || booking.RoomId <= 0)
            throw new ArgumentException("Customer ID and Room ID must be valid."); if (booking.CheckInDate >= booking.CheckOutDate) throw new ArgumentException("Check-out date must be after check-in date."); if (booking.NumberOfGuests <= 0) throw new ArgumentException("Number of guests must be greater than zero."); if (booking.PricePerNight <= 0) throw new ArgumentException("Price per night must be greater than zero.");
    }
}