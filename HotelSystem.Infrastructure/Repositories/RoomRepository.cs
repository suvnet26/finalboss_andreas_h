using Dapper;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
using MySql.Data.MySqlClient;

namespace HotelSystem.Infrastructure.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly string _connectionString;

    // constructor som tar en connection string som parameter
    public RoomRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // metod för att hämta tillgängliga rum
    public List<Room> GetAvailableRooms(
        DateOnly arrivalDate,
        DateOnly departureDate)
    {
        const string sql = """
            SELECT r.Id, r.RoomNumber, r.Floor, r.IsActive, r.RoomTypeId
            FROM Room r
            WHERE r.IsActive = TRUE
              AND NOT EXISTS (
                  SELECT 1
                  FROM ReservationRoom rr
                  WHERE rr.RoomId = r.Id
                    AND rr.ArrivalDate < @DepartureDate
                    AND rr.DepartureDate > @ArrivalDate
              );
            """;

        using var connection = new MySqlConnection(_connectionString);

        return connection.Query<Room>(sql, new
        {
            ArrivalDate = arrivalDate.ToDateTime(TimeOnly.MinValue),
            DepartureDate = departureDate.ToDateTime(TimeOnly.MinValue)
        }).AsList();
    }

    // metod för att lägga till ett nytt rum
    public int AddRoom(Room room)
    {
        string sql = """
            INSERT INTO Room (RoomNumber, Floor, IsActive, RoomTypeId)
            VALUES (@RoomNumber, @Floor, @IsActive, @RoomTypeId);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<int>(sql, room);
    }

    // metod för att aktivera eller inaktivera ett rum (true = aktiv, false = inaktiv)
    public bool SetRoomActive(int roomId, bool isActive)
    {
        const string sql = "UPDATE Room SET IsActive = @IsActive WHERE Id = @RoomId;";

        using var connection = new MySqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { RoomId = roomId, IsActive = isActive });

        return rowsAffected > 0;
    }
    
}