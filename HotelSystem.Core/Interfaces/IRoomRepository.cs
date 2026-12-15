using HotelSystem.Core.Models;

namespace HotelSystem.Core.Interfaces;

public interface IRoomRepository
{
    List<Room> GetAvailableRooms(DateOnly arrivalDate, DateOnly departureDate);
    int AddRoom(Room room);
    bool SetRoomActive(int roomId, bool isActive);

}