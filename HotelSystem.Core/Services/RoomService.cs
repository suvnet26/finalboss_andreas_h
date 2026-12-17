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

        return _roomRepository.AddRoom(room);
    }

    // metod för att ändra status på ett rum (aktivt/inaktivt)
    public bool SetRoomActive(int roomId, bool isActive)
    {
        if (roomId <= 0)
        {
            throw new ArgumentException("Room ID must be a positive number.");
        }

        return _roomRepository.SetRoomActive(roomId, isActive);
    }

    // metod för att lägga till rumstyp
    public int AddRoomType(RoomType roomType)
    {
        if (roomType == null)
        {
            throw new ArgumentNullException("Room type cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(roomType.Name))
        {
            throw new ArgumentException("Room type name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(roomType.Description))
        {
            throw new ArgumentException("Room type description cannot be empty.");
        }

        if (roomType.Capacity <= 0)
        {
            throw new ArgumentException("Room type capacity must be a positive number.");
        }

        if (roomType.PricePerNight <= 0)
        {
            throw new ArgumentException("Room type price per night must be a positive number.");
        }

        return _roomRepository.AddRoomType(roomType);
    }

    // metod för att uppdatera priset per natt för en rumstyp
    public bool UpdateRoomTypePrice(int roomTypeId, decimal newPrice)
    {
        if (roomTypeId <= 0)
        {
            throw new ArgumentException("Room type ID must be a positive number.");
        }

        if (newPrice <= 0)
        {
            throw new ArgumentException("New price must be a positive number.");
        }

        return _roomRepository.UpdateRoomTypePrice(roomTypeId, newPrice);
    }

    // metod för att hämta priset per natt för en rumstyp
    public decimal GetRoomTypePrice(int roomTypeId)
    {
        if (roomTypeId <= 0)
        {
            throw new ArgumentException("Room type ID must be a positive number.");
        }

        return _roomRepository.GetRoomTypePrice(roomTypeId);
    }
}