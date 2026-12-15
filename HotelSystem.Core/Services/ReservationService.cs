namespace HotelSystem.Core.Services;

// service class for handling reservation operations
public class ReservationService
{

    // method for calculating total price of a reservation based on num of nights and price per night
    public decimal CalculateTotalPrice(int numOfNights, decimal pricePerNight)
    {
        return numOfNights * pricePerNight;
    }

    // method for checking if a reservation is valid based on number of guests and total room capacity
    // a reservation can have many rooms, so checking for total capacity is important
    public bool IsReservationValid(int numOfGuests, int totalRoomCapacity)
    {
        if (numOfGuests > 0 && totalRoomCapacity > 0 && numOfGuests <= totalRoomCapacity)
        {
            return true;
        }
        return false;
    }

    // method for checking if stay dates are valid (arrival date has to be before departure date)
    // also checks if arrival date is not in the past
    public void ValidateStayDates(DateTime arrivalDate, DateTime departureDate)
    {
        if (arrivalDate >= departureDate)
        {
            throw new ArgumentException("Departure date must be after arrival date.");
        }
        
        if (arrivalDate < DateTime.Today)
        {
            throw new ArgumentException("Arrival date cannot be in the past.");
        }
        
    }

    // method to check wether a room is available for the given dates
    // implementation coming soon (hopefully)
    public bool IsRoomAvailable(int roomId, DateTime arrivalDate, DateTime departureDate)
    {
        return true;
    }
}