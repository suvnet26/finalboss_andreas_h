using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models; 

namespace HotelSystem.Tests;

public class FakeReservationRepository : IReservationRepository
{

    public Reservation? SavedReservation;

    public bool CheckInRoom(int reservationId, DateTime actualArriveDate)
    {
        throw new NotImplementedException();
    }

    public bool CheckOutRoom(int reservationId, DateTime actualDepartureDate)
    {
        throw new NotImplementedException();
    }

    public int CreateReservation(Reservation reservation, IReadOnlyCollection<ReservationRoom> rooms)
    {
        SavedReservation = reservation;
        return 1; // 
    }

    public List<Reservation> GetAllReservations()
    {
        throw new NotImplementedException();
    }

    public Reservation? GetReservationById(int reservationId)
    {
        throw new NotImplementedException();
    }

    public List<Reservation> GetReservationsByCustomerId(int customerId)
    {
        throw new NotImplementedException();
    }

    public List<ReservationRoom> GetRoomsForReservation(int reservationId)
    {
        throw new NotImplementedException();
    }
}