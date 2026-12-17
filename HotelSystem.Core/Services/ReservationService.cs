using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

namespace HotelSystem.Core.Services;

// service class for handling reservation operations
public class ReservationService
{

    private readonly IRoomRepository _roomRepository;
    private readonly IReservationRepository _reservationRepository;

    public ReservationService(IRoomRepository roomRepository, IReservationRepository reservationRepository)
    {
        _roomRepository = roomRepository;
        _reservationRepository = reservationRepository;
    }

    // method for calculating total price of a reservation based on num of nights and price per night
    public decimal CalculateTotalPrice(int numOfNights, decimal pricePerNight)
    {
        return numOfNights * pricePerNight;
    }

    // method for checking if a reservation is valid based on number of guests and total room capacity
    // a reservation can have many rooms, so checking for total capacity is important
    public void IsReservationValid(int numOfGuests, int totalRoomCapacity)
    {
        if (numOfGuests > 0 && totalRoomCapacity > 0 && numOfGuests >= totalRoomCapacity)
        {
            throw new ArgumentException("Number of guests exceeds total room capacity.");
        }
    }

    // method for checking if stay dates are valid (arrival date has to be before departure date)
    // also checks if arrival date is not in the past
    public void ValidateStayDates(DateOnly arrivalDate, DateOnly departureDate)
    {
        if (arrivalDate >= departureDate)
        {
            throw new ArgumentException("Departure date must be after arrival date.");
        }
        
        if (arrivalDate < DateOnly.FromDateTime(DateTime.Now))
        {
            throw new ArgumentException("Arrival date cannot be in the past.");
        }
        
    }

    // method to check wether a room is available for the given dates
    // implementation coming soon (hopefully)
    public bool IsRoomAvailable(int roomId, DateOnly arrivalDate, DateOnly departureDate)
    {
        return true;
    }

    // method to get all available rooms for the given dates
    public List<RoomDetails> GetAvailableRooms(DateOnly arrival, DateOnly departure)
    {
        ValidateStayDates(arrival, departure);
    
        return _roomRepository.GetAvailableRooms(arrival, departure);
    }

    public int ReserveRoom(int customerId, int numOfGuests, DateOnly arrivalDate, DateOnly departureDate, List<int> roomIds)
    {
        int numOfNights = departureDate.DayNumber - arrivalDate.DayNumber;
        int totalCapacity = 0;
        var reservation = new Reservation
        {
            CustomerId = customerId,
            NumOfGuests = numOfGuests,
            CreatedAt = DateTime.Now,
            TotalPrice = 0
        };

        var reservationRooms = new List<ReservationRoom>(); 

        foreach (var roomId in roomIds)
        {   
            totalCapacity += _roomRepository.GetRoomCapacity(roomId);
            decimal price = _roomRepository.GetPricePerNight(roomId);   
            reservation.TotalPrice += CalculateTotalPrice(numOfNights, price);
            reservationRooms.Add(new ReservationRoom
            {
                RoomId = roomId,
                ArrivalDate = arrivalDate,
                DepartureDate = departureDate
            });
        }   

        if (numOfGuests > totalCapacity)
        {
            throw new ArgumentException("Number of guests exceeds total room capacity.");
        }

        int reservationId = _reservationRepository.CreateReservation(reservation, reservationRooms);
        
        return reservationId;
    }

    // metod för att hämta alla rum som är kopplade till en viss reservation
    public List<ReservationRoom> GetReservationRooms(int reservationId)
    {
        return _reservationRepository.GetRoomsForReservation(reservationId);
    }

    // metod för att hämta alla reservationer
    public List<Reservation> GetAllReservations()
    {
        return _reservationRepository.GetAllReservations();
    }

    // metod för att checka in ett rum
    public bool CheckInReservation(int reservationId)
    {
        var reservations = _reservationRepository.GetRoomsForReservation(reservationId);
        if (reservations == null || reservations.Count == 0)
        {
            throw new ArgumentException("No rooms found for the given reservation ID.");
        }

        foreach (var reservationRoom in reservations)
        {
            if (reservationRoom.ArrivalDate > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Cannot check in before the arrival date.");
            } 
            
            if (reservationRoom.DepartureDate < DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Cannot check in after the departure date.");
            }

            if (reservationRoom.ActualArrivalDate != null)
            {
                throw new ArgumentException("Room has already been checked in.");
            }
        }
        return _reservationRepository.CheckInRoom(reservationId, DateTime.Now);
    }

    // metod för att checka ut ett rum
    public bool CheckOutReservation(int reservationId)
    {
        var reservations = _reservationRepository.GetRoomsForReservation(reservationId);
        if (reservations == null || reservations.Count == 0)
        {
            throw new ArgumentException("No rooms found for the given reservation ID.");
        }

        foreach (var reservationRoom in reservations)
        {
            if (reservationRoom.ActualArrivalDate == null)
            {
                throw new ArgumentException("Cannot check out a room that hasn't been checked in.");
            }

            if (reservationRoom.DepartureDate < DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Cannot check out after the departure date.");
            }

            if (reservationRoom.ActualDepartureDate != null)
            {
                throw new ArgumentException("Room has already been checked out.");
            }
            
        }
        return _reservationRepository.CheckOutRoom(reservationId, DateTime.Now);
    }
}