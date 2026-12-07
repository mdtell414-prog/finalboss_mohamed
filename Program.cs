using HotelSystem.Database;

var database = new DatabaseConnection();

try
{
    using var connection = database.GetConnection();
    await connection.OpenAsync();

    using var command = connection.CreateCommand();

    command.CommandText = "SELECT COUNT(*) FROM Customer;";

    var result = await command.ExecuteScalarAsync();

    Console.WriteLine($"Total customers: {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
}