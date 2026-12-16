using HotelSystem.Core.Models;

namespace HotelSystem.Core.Interfaces;

public interface IReservationRepository
{
    int CreateReservation(Reservation reservation, IReadOnlyCollection<ReservationRoom> rooms);
    List<Reservation> GetReservationsByCustomerId(int customerId);
    List<Reservation> GetAllReservations();
    List<ReservationRoom> GetRoomsForReservation(int reservationId);

    bool CheckInRoom(int reservationId, DateTime actualArriveDate);
    bool CheckOutRoom(int reservationId, DateTime actualDepartureDate);
    Reservation? GetReservationById(int reservationId);
}