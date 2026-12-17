
using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();

var customerRepository = new CustomerRepository(database);
var customerService = new CustomerService(customerRepository);

var roomRepository = new RoomRepository(database);
var roomService = new RoomService(roomRepository);

var bookingRepository = new BookingRepository(database);
var bookingService = new BookingService(bookingRepository, roomService);

var reviewRepository = new ReviewRepository(database);
var reviewService = new ReviewService(reviewRepository);

try
{
    var customers = await customerService.GetAllCustomers();

    Console.WriteLine("All Customers:");

    foreach (var customer in customers)
    {
        Console.WriteLine(
        $"ID: {customer.Id}, Name: {customer.Name}, Phone: {customer.Phone}, Email: {customer.Email}");
    }

    Console.WriteLine();

    var room = await roomService.GetRoomById(1);

    if (room != null)
    {
        Console.WriteLine("Room Information:");
        Console.WriteLine($"Room: {room.RoomNumber}");
        Console.WriteLine($"Type: {room.RoomTypeName}");
        Console.WriteLine($"Price: {room.StandardPrice}");
    }

    Console.WriteLine();

    var roomFive = await roomService.GetRoomById(5);

    if (roomFive != null)
        Console.WriteLine($"Room 5 capacity: {roomFive.Capacity}");

    Console.WriteLine();

    var bookings = await bookingService.GetAllBookings();

    Console.WriteLine("All Bookings:");

    foreach (var booking in bookings)
    {
        Console.WriteLine(
        $"Booking ID: {booking.Id}, Customer ID: {booking.CustomerId}, Room ID: {booking.RoomId}, Status: {booking.Status}");
    }

    Console.WriteLine();

    try
    {
        var invalidBooking = new Booking
        {
            CustomerId = 1,
            RoomId = 5,
            CheckInDate = new DateTime(2027, 1, 5),
            CheckOutDate = new DateTime(2027, 1, 3),
            NumberOfGuests = 1,
            PricePerNight = 2000,
            Status = "Confirmed"
        };

        await bookingService.AddBooking(invalidBooking);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation test passed: {ex.Message}");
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
        Console.WriteLine($"Availability test passed: {ex.Message}");
    }

    try
    {
        var invalidCapacityBooking = new Booking
        {
            CustomerId = 1,
            RoomId = 5,
            CheckInDate = new DateTime(2027, 1, 4),
            CheckOutDate = new DateTime(2027, 1, 6),
            NumberOfGuests = 5,
            PricePerNight = 2000,
            Status = "Confirmed"
        };

        await bookingService.AddBooking(invalidCapacityBooking);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Capacity test passed: {ex.Message}");
    }

    Console.WriteLine();

    Console.WriteLine("Booking check-in and check-out tests were completed earlier.");

    var updatedBooking = await bookingService.GetBookingById(6);
    Console.WriteLine($"Booking 6 status: {updatedBooking?.Status}");

    var reviews = await reviewService.GetAllReviews();

    if (!reviews.Any(r => r.BookingId == 6))
    {
        var newReview = new Review
        {
            BookingId = 6,
            Rating = 4,
            Comment = "Very good service.",
            ReviewDate = DateTime.Today
        };

        await reviewService.AddReview(newReview);
        Console.WriteLine("Review added successfully.");
    }
    else
    {
        Console.WriteLine("Review for booking 6 already exists.");
    }

    reviews = await reviewService.GetAllReviews();

    Console.WriteLine("All Reviews:");

    foreach (var review in reviews)
    {
        Console.WriteLine(
        $"Review ID: {review.Id}, Booking ID: {review.BookingId}, Rating: {review.Rating}, Comment: {review.Comment}");
    }

    Console.WriteLine("All Reviews:");

    foreach (var review in reviews)
    {
        Console.WriteLine(
            $"Review ID: {review.Id}, Booking ID: {review.BookingId}, Rating: {review.Rating}, Comment: {review.Comment}");
    }
}


catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}