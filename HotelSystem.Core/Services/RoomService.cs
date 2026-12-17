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
        if (room == null)
        {
            throw new ArgumentNullException("Room cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(room.RoomNumber))
        {
            throw new ArgumentException("Room number cannot be empty.");
        }

        if (room.Floor <= 0)
        {
            throw new ArgumentException("Floor number must be a positive number.");
        }

        if (room.RoomTypeId <= 0)
        {
            throw new ArgumentException("Room type ID must be a positive number.");
        }

        if (room.IsActive != true && room.IsActive != false)
        {
            throw new ArgumentException("IsActive must be either true or false.");
        }

        return _roomRepository.AddRoom(room);
    }

    // metod för att ändra status på ett rum (aktivt/inaktivt)
    public bool SetRoomActive(int roomId, bool isActive)
    {
        return _roomRepository.SetRoomActive(roomId, isActive);
    }
}