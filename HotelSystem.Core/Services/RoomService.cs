using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
namespace HotelSystem.Core.Services;
public class RoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    // metod för att lägga till nytt rum
    public int AddRoom(Room room)
    {
        return _roomRepository.AddRoom(room);
    }

    // metod för att ändra status på ett rum (aktivt/inaktivt)
    public bool SetRoomActive(int roomId, bool isActive)
    {
        return _roomRepository.SetRoomActive(roomId, isActive);
    }
}