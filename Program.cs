using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();
var roomRepository = new RoomRepository(database);
var roomService = new RoomService(roomRepository);

try
{
    var rooms = await roomService.GetAllRooms();
    Console.WriteLine("All rooms:");

    foreach (var room in rooms)
    {
        Console.WriteLine($"ID: {room.Id}, Room: {room.RoomNumber}, Room Type ID: {room.RoomTypeId}, Active: {room.IsActive}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}