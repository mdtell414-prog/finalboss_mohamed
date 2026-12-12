namespace HotelSystem.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public int RoomTypeId { get; set; }
    public bool Isactive { get; set; }
}