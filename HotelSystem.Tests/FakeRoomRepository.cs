using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

public class FakeRoomRepository : IRoomRepository
{
    public int AddRoom(Room room)
    {
        throw new NotImplementedException();
    }

    public List<Room> GetAvailableRooms(DateOnly arrivalDate, DateOnly departureDate)
    {
        throw new NotImplementedException();
    }

    public decimal GetPricePerNight(int roomId)
    {
        throw new NotImplementedException();
    }

    public Room GetRoomById(int roomId)
    {
        throw new NotImplementedException();
    }

    public int GetRoomCapacity(int roomId)
    {
        throw new NotImplementedException();
    }

    public bool SetRoomActive(int roomId, bool isActive)
    {
        throw new NotImplementedException();
    }
}