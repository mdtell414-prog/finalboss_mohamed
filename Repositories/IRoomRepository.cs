using HotelSystem.Models;

namespace HotelSystem.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllRooms();
    Task<Room?> GetRoomById(int id);
    Task AddRoom(Room room);
    Task UpdateRoom(Room room);
    Task DeleteRoom(int id);
}