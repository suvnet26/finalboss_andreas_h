namespace HotelSystem.Core.Models;

public class RoomDetails
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    public string RoomTypeName { get; set; } = "";
    public string RoomTypeDescription { get; set; } = "";
    public int RoomTypeCapacity { get; set; }
    public decimal RoomTypePricePerNight { get; set; }
}