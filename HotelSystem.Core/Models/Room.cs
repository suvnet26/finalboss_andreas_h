namespace HotelSystem.Core.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    public bool IsActive { get; set; }
    public int RoomTypeId { get; set; }
}