namespace HotelSystem.Models;

public class RoomType
{
    public int Id { get; set; }
    public string TypeName { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal StandardPrice { get; set; }
    public int Capacity { get; set; }
}