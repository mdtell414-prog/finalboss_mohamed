using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();

var roomRepository = new RoomRepository(database);
var roomService = new RoomService(roomRepository);

var bookingRepository = new BookingRepository(database);
var bookingService = new BookingService(bookingRepository);

try
{
    var room = await roomService.GetRoomById(1);

    if (room != null)
    {
        Console.WriteLine("Room Information:");
        Console.WriteLine($"Room: {room.RoomNumber}");
        Console.WriteLine($"Type: {room.RoomTypeName}");
        Console.WriteLine($"Price: {room.StandardPrice}");
    }
    else
    {
        Console.WriteLine("Room not found.");
    }

    Console.WriteLine();

    var bookings = await bookingService.GetAllBookings();

    Console.WriteLine("All Bookings:");

    foreach (var booking in bookings)
    {
        Console.WriteLine(
        $"Booking ID: {booking.Id}, Customer ID: {booking.CustomerId}, Room ID: {booking.RoomId}, Status: {booking.Status}");
    }

    Console.WriteLine();

    var selectdBooking = await bookingService.GetBookingById(2);

    if (selectdBooking != null)
    {
        Console.WriteLine($"Found Booking: {selectdBooking.Id}");
        Console.WriteLine($"Customer ID: {selectdBooking.CustomerId}");
        Console.WriteLine($"Room ID: {selectdBooking.RoomId}");
        Console.WriteLine($"Status: {selectdBooking.Status}");
    }
    else
    {
        Console.WriteLine("Booking not found.");
    }

    var bookingsAfterAdd = await bookingService.GetAllBookings();

    foreach (var booking in bookingsAfterAdd)
    {
        Console.WriteLine(
        $"Booking ID: {booking.Id}, Customer ID: {booking.CustomerId}, Room ID: {booking.RoomId}, Status: {booking.Status}");
    }

    var bookingToUpdate = await bookingService.GetBookingById(6);

    if (bookingToUpdate != null)
    {
        bookingToUpdate.PricePerNight = 2100;

        await bookingService.UpdateBooking(bookingToUpdate);

        Console.WriteLine("Booking updated successfully!");
        Console.WriteLine($"New price: {bookingToUpdate.PricePerNight}");
    }

    var updatedBooking = await bookingService.GetBookingById(6);

    if (updatedBooking != null)
    {
        Console.WriteLine($"Verified price: {updatedBooking.PricePerNight}");
    }

    await bookingService.DeleteBooking(5);

    Console.WriteLine("Booking deleted successfully!");

    var deletedBooking = await bookingService.GetBookingById(5);

    if (deletedBooking == null)
    {
        Console.WriteLine("Verified: Booking no longer exists.");
    }

    try
    {
        var invalidBooking = new Booking
        {
            CustomerId = 1,
            RoomId = 5,
            CheckInDate = new DateTime(2027, 1, 5),
            CheckOutDate = new DateTime(2027, 1, 3),
            NumberOfGuests = 1,
            PricePerNight = 2000
        };

        await bookingService.AddBooking(invalidBooking);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation error: {ex.Message}");
    }

    try
    {
        var duplicateBooking = new Booking
        {
            CustomerId = 1,
            RoomId = 5,
            CheckInDate = new DateTime(2027, 1, 1),
            CheckOutDate = new DateTime(2027, 1, 3),
            NumberOfGuests = 1,
            PricePerNight = 2000,
            Status = "Confirmed"
        };

        await bookingService.AddBooking(duplicateBooking);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Availability error: {ex.Message}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}