using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

public class FakeRoomRepository : IRoomRepository
{
    public int AddRoom(Room room)
    {
        throw new NotImplementedException();
    }

    public int AddRoomType(RoomType roomType)
    {
        throw new NotImplementedException();
    }

    public List<RoomDetails> GetAvailableRooms(DateOnly arrivalDate, DateOnly departureDate)
    {
        throw new NotImplementedException();
    }

    public decimal GetPricePerNight(int roomId) => 100m;

    public Room GetRoomById(int roomId)
    {
        throw new NotImplementedException();
    }

    public int GetRoomCapacity(int roomId) => 2;
    public decimal GetRoomTypePrice(int roomTypeId)
    {
        throw new NotImplementedException();
    }

    public bool SetRoomActive(int roomId, bool isActive)
    {
        throw new NotImplementedException();
    }

    public bool UpdateRoomTypePrice(int roomTypeId, decimal newPrice)
    {
        throw new NotImplementedException();
    }
}