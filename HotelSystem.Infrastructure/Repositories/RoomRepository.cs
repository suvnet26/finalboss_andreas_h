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
    public List<RoomDetails> GetAvailableRooms(
        DateOnly arrivalDate,
        DateOnly departureDate)
    {
        const string sql = """
            SELECT
                r.Id AS RoomId,
                r.RoomNumber,
                r.Floor,
                rt.Name AS RoomTypeName,
                rt.Description AS RoomTypeDescription,
                rt.Capacity AS RoomTypeCapacity,
                rt.PricePerNight AS RoomTypePricePerNight
            FROM Room r
            JOIN RoomType rt ON rt.Id = r.RoomTypeId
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

        return connection.Query<RoomDetails>(sql, new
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
    
    // metod för att hämta capacity för ett specifikt rum
    public int GetRoomCapacity(int roomId)
    {
        const string sql = "SELECT Capacity FROM RoomType WHERE Id = (SELECT RoomTypeId FROM Room WHERE Id = @RoomId);";

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<int>(sql, new { RoomId = roomId });
    }

    // metod för att hämta pris per natt för ett specifikt rum
    public decimal GetPricePerNight(int roomId)
    {
        const string sql = """
            SELECT rt.PricePerNight
            FROM Room r
            JOIN RoomType rt ON rt.Id = r.RoomTypeId
            WHERE r.Id = @RoomId;
            """;

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<decimal>(sql, new { RoomId = roomId });
    }

    // metod för att hämta ett rum baserat på ID
    public Room GetRoomById(int roomId)
    {
        const string sql = "SELECT Id, RoomNumber, Floor, IsActive, RoomTypeId FROM Room WHERE Id = @RoomId;";

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<Room>(sql, new { RoomId = roomId });
    }

    // metod för att lägga till rumstyper
    public int AddRoomType(RoomType roomType)
    {
        const string sql = """
            INSERT INTO RoomType (Name, Description, Capacity, PricePerNight)
            VALUES (@Name, @Description, @Capacity, @PricePerNight);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<int>(sql, roomType);
    }

    // metod för att uppdatera priset per natt för en specifik rumstyp
    public bool UpdateRoomTypePrice(int roomTypeId, decimal newPrice)
    {
        const string sql = "UPDATE RoomType SET PricePerNight = @NewPrice WHERE Id = @RoomTypeId;";

        using var connection = new MySqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { RoomTypeId = roomTypeId, NewPrice = newPrice });

        return rowsAffected > 0;
    }

    // metod för att hämta priset per natt för en specifik rumstyp
    public decimal GetRoomTypePrice(int roomTypeId)
    {
        const string sql = "SELECT PricePerNight FROM RoomType WHERE Id = @RoomTypeId;";

        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingle<decimal>(sql, new { RoomTypeId = roomTypeId });
    }

}