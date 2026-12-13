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
}