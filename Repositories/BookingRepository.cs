using HotelSystem.Database;
using HotelSystem.Models;
using MySqlConnector;

namespace HotelSystem.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly DatabaseConnection _database;

    public BookingRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public async Task<List<Booking>> GetAllBookings()
    {
        var bookings = new List<Booking>();
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"SELECT
        id,
        customer_id,
        room_id,
        check_in_date,
        check_out_date,
        number_of_guests,
        price_per_night,
        status
        FROM Booking";

        using var command = new MySqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bookings.Add(new Booking
            {
                Id = reader.GetInt32("id"),
                CustomerId = reader.GetInt32("customer_id"),
                RoomId = reader.GetInt32("room_id"),
                CheckInDate = reader.GetDateTime("check_in_date"),
                CheckOutDate = reader.GetDateTime("check_out_date"),
                NumberOfGuests = reader.GetInt32("number_of_guests"),
                PricePerNight = reader.GetDecimal("price_per_night"),
                Status = reader.GetString("status")
            });
        }

        return bookings;
    }

    public async Task<Booking?> GetBookingById(int id)
    {
        var bookings = new List<Booking>();
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"SELECT
        id,
        customer_id,
        room_id,
        check_in_date,
        check_out_date,
        number_of_guests,
        price_per_night,
        status
        FROM Booking
        WHERE id =@id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Booking
            {
                Id = reader.GetInt32("id"),
                CustomerId = reader.GetInt32("customer_id"),
                RoomId = reader.GetInt32("room_id"),
                CheckInDate = reader.GetDateTime("check_in_date"),
                CheckOutDate = reader.GetDateTime("check_out_date"),
                NumberOfGuests = reader.GetInt32("number_of_guests"),
                PricePerNight = reader.GetDecimal("price_per_night"),
                Status = reader.GetString("status")
            };
        }

        return null;
    }


    public async Task AddBooking(Booking booking)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"INSERT INTO Booking
        (customer_id, room_id, check_in_date, check_out_date,
        number_of_guests, price_per_night, status)
        VALUES
        (@customerId, @roomId, @checkInDate, @checkOutDate,
        @numberOfGuests, @pricePerNight, @status)";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@customerId", booking.CustomerId);
        command.Parameters.AddWithValue("@roomId", booking.RoomId);
        command.Parameters.AddWithValue("@checkInDate", booking.CheckInDate);
        command.Parameters.AddWithValue("@checkOutDate", booking.CheckOutDate);
        command.Parameters.AddWithValue("@numberOfGuests", booking.NumberOfGuests);
        command.Parameters.AddWithValue("@pricePerNight", booking.PricePerNight);
        command.Parameters.AddWithValue("@status", booking.Status);

        await command.ExecuteNonQueryAsync();
    }


    public async Task UpdateBooking(Booking booking)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"UPDATE Booking SET
        customer_id = @customerId,
        room_id = @roomId,
        check_in_date = @checkInDate,
        check_out_date = @checkOutDate,
        number_of_guests = @numberOfGuests,
        price_per_night = @pricePerNight,
        status = @status
        WHERE id = @id";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@customerId", booking.CustomerId);
        command.Parameters.AddWithValue("@roomId", booking.RoomId);
        command.Parameters.AddWithValue("@checkInDate", booking.CheckInDate);
        command.Parameters.AddWithValue("@checkOutDate", booking.CheckOutDate);
        command.Parameters.AddWithValue("@numberOfGuests", booking.NumberOfGuests);
        command.Parameters.AddWithValue("@pricePerNight", booking.PricePerNight);
        command.Parameters.AddWithValue("@status", booking.Status);
        command.Parameters.AddWithValue("@id", booking.Id);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteBooking(int id)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = "DELETE FROM Booking WHERE id = @id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> IsRoomAvailable(
int roomId,
DateTime checkInDate,
DateTime checkOutDate,
int? excludeBookingId = null)
    {
        using var connection = _database.GetConnection();
        await connection.OpenAsync();

        const string query = @"
SELECT COUNT(*)
FROM Booking
WHERE room_id = @roomId
AND check_in_date < @checkOutDate
AND check_out_date > @checkInDate
AND (@excludeBookingId IS NULL OR id <> @excludeBookingId)";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@roomId", roomId);
        command.Parameters.AddWithValue("@checkInDate", checkInDate);
        command.Parameters.AddWithValue("@checkOutDate", checkOutDate);
        command.Parameters.AddWithValue("@excludeBookingId",
        excludeBookingId.HasValue ? excludeBookingId.Value : DBNull.Value);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());

        return count == 0;
    }
}