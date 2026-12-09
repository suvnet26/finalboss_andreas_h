namespace HotelSystem.Core.Models;

public class ReservationRoom
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int RoomId { get; set; }
    public DateOnly ArrivalDate { get; set; }
    public DateOnly DepartureDate { get; set; }
    public DateTime? ActualArrivalDate { get; set; }
    public DateTime? ActualDepartureDate { get; set; }
}