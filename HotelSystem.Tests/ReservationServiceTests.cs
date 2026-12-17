using HotelSystem.Core.Services;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

namespace HotelSystem.Tests;

public class ReservationServiceTests
{
    private readonly ReservationService _service = new ReservationService
    (new FakeRoomRepository(), new FakeReservationRepository());
    private readonly DateOnly _arrivalDate = DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public void ValidateStayDates_DoesNotThrowForValidDates()
    {
        var arrivalDate = _arrivalDate;
        var departureDate = _arrivalDate.AddDays(2);
    
        _service.ValidateStayDates(arrivalDate, departureDate); 
    }

    [Fact]
    public void ValidateStayDates_ThrowsWhenDepartureIsBeforeArrival()
    {

        var arrivalDate = _arrivalDate.AddDays(1);
        var departureDate = _arrivalDate;

        Assert.Throws<ArgumentException>(() =>
            _service.ValidateStayDates(arrivalDate, departureDate));
    }

    [Fact]
    public void ReserveRoom_TooManyGuests_ThrowsAndDontSave()
    {
        var reservation = new FakeReservationRepository();
        var service = new ReservationService(new FakeRoomRepository(), reservation);

        Assert.Throws<ArgumentException>(() =>
            service.ReserveRoom(1, 3, _arrivalDate, _arrivalDate.AddDays(2), new List<int> { 101 }));

        Assert.Null(reservation.SavedReservation);
    }

    [Fact]
    public void ReserveRoom_OneRoomTwoNights_SavesCorrectTotalPrice()
    {
        var reservation = new FakeReservationRepository();
        var service = new ReservationService(new FakeRoomRepository(), reservation);

        service.ReserveRoom(1, 2, _arrivalDate, _arrivalDate.AddDays(2), new List<int> { 101 });

        Assert.NotNull(reservation.SavedReservation);
        Assert.Equal(200m, reservation.SavedReservation!.TotalPrice);
    }
}