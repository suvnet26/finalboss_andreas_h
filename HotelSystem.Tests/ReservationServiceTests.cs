using HotelSystem.Core.Services;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

namespace HotelSystem.Tests;

public class ReservationServiceTests
{
    private readonly ReservationService _service = new ReservationService
    (new FakeRoomRepository(), new FakeReservationRepository());

    [Fact]
    public void ValidateStayDates_DoesNotThrowForValidDates()
    {
        var arrivalDate = DateOnly.FromDateTime(DateTime.Now);
        var departureDate = arrivalDate.AddDays(2);
    
        _service.ValidateStayDates(arrivalDate, departureDate); 
    }

    [Fact]
    public void ValidateStayDates_ThrowsWhenDepartureIsBeforeArrival()
    {

        var arrivalDate = DateOnly.FromDateTime(DateTime.Now).AddDays(1);
        var departureDate = DateOnly.FromDateTime(DateTime.Now);

        Assert.Throws<ArgumentException>(() =>
            _service.ValidateStayDates(
                new DateOnly(2026, 12, 12),
                new DateOnly(2026, 12, 10)));
    }
}