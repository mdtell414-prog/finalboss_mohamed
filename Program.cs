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

    if (rooms.Count > 0)
    {
        var room = await roomService.GetRoomById(rooms[0].Id);
        if (room != null)
        {
            Console.WriteLine("\nRoom found:");
            Console.WriteLine($"Room number: {room.RoomNumber}");
        }
    }
    else
    {
        Console.WriteLine("No rooms found.");
    }

    var updatedRooms = await roomService.GetAllRooms();

    foreach (var room in updatedRooms)
    {
        Console.WriteLine($"Room: {room.RoomNumber}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}