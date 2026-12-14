namespace HotelSystem.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public int RoomTypeId { get; set; }
    public bool IsActive { get; set; }
    public string RoomTypeName { get; set; } = "";
    public decimal StandardPrice { get; set; }
    public int Capacity { get; set; }
}