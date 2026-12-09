namespace HotelSystem.Core.Models;

public class Reservation
{
    public int Id { get; set; }
    public int NumOfGuests { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalPrice { get; set; }
    public int CustomerId { get; set; }
}