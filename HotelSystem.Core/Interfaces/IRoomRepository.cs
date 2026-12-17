using HotelSystem.Core.Models;

namespace HotelSystem.Core.Interfaces;

public interface IRoomRepository
{
    List<RoomDetails> GetAvailableRooms(DateOnly arrivalDate, DateOnly departureDate);
    int AddRoom(Room room);
    bool SetRoomActive(int roomId, bool isActive);
    int GetRoomCapacity(int roomId);
    decimal GetPricePerNight(int roomId);
    Room GetRoomById(int roomId);
    public int AddRoomType(RoomType roomType);
    bool UpdateRoomTypePrice(int roomTypeId, decimal newPrice);
    decimal GetRoomTypePrice(int roomTypeId);

}