namespace HotelSystem.Core.Models;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
}