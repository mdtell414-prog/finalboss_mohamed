using HotelSystem.Models;
using HotelSystem.Repositories;

namespace HotelSystem.Services;

public class RoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<List<Room>> GetAllRooms()
    {
        return await _roomRepository.GetAllRooms();
    }

    public async Task<Room?> GetRoomById(int id)
    {
        return await _roomRepository.GetRoomById(id);
    }

    public async Task AddRoom(Room room)
    {
        await _roomRepository.AddRoom(room);
    }

    public async Task UpdateRoom(Room room)
    {
        await _roomRepository.UpdateRoom(room);
    }

    public async Task DeleteRoom(int id)
    {
        await _roomRepository.DeleteRoom(id);
    }
}