using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();
var roomRepository = new RoomRepository(database);
var roomService = new RoomService(roomRepository);

try
{
    var room = await roomService.GetRoomById(1);

    if (room != null)
    {
        Console.WriteLine($"Room: {room.RoomNumber}");
        Console.WriteLine($"Type: {room.RoomTypeName}");
        Console.WriteLine($"Price: {room.StandardPrice}");
    }
    else
    {
        Console.WriteLine($"Room not found.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}