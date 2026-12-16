using Dapper;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
using MySql.Data.MySqlClient;

namespace HotelSystem.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly string _connectionString;

    public ReservationRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // metod för att skapa en ny reservation och dess tillhörande rum, 
    // returnerar det nya reservationens ID
    public int CreateReservation(
        Reservation reservation,
        IReadOnlyCollection<ReservationRoom> rooms)
    {
        if (rooms.Count == 0)
        {
            throw new ArgumentException("A reservation must include at least one room.");
        }

        const string insertReservationSql = """
            INSERT INTO Reservation (NumOfGuests, CreatedAt, TotalPrice, CustomerId)
            VALUES (@NumOfGuests, @CreatedAt, @TotalPrice, @CustomerId);
            """;

        const string insertRoomSql = """
            INSERT INTO ReservationRoom
                (ReservationId, RoomId, ArrivalDate, DepartureDate)
            VALUES
                (@ReservationId, @RoomId, @ArrivalDate, @DepartureDate);
            """;

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        connection.Execute(insertReservationSql, reservation, transaction);

        int reservationId = connection.QuerySingle<int>(
            "SELECT LAST_INSERT_ID();",
            transaction: transaction);

        foreach (var room in rooms)
        {
            connection.Execute(insertRoomSql, new
            {
                ReservationId = reservationId,
                room.RoomId,
                ArrivalDate = room.ArrivalDate.ToDateTime(TimeOnly.MinValue),
                DepartureDate = room.DepartureDate.ToDateTime(TimeOnly.MinValue)
            }, transaction);
        }

        transaction.Commit();
        return reservationId;
    }

    // metod för att hämta alla reservationer för en viss kund
    // returnar en lista med reservation objekt
    public List<Reservation> GetReservationsByCustomerId(int customerId)
    {
        const string sql = "SELECT * FROM Reservation WHERE CustomerId = @CustomerId;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.Query<Reservation>(sql, new { CustomerId = customerId }).AsList();
    }

    // metod för att hämta alla reservationer
    // returnar en lista med reservation objekt
    public List<Reservation> GetAllReservations()
    {
        const string sql = "SELECT * FROM Reservation;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.Query<Reservation>(sql).AsList();
    }

    // metod för att hämta alla rum som är kopplade till en viss reservation
    // returnar en lista med ReservationRoom-objekt
    public List<ReservationRoom> GetRoomsForReservation(int reservationId)
    {
        const string sql = "SELECT * FROM ReservationRoom WHERE ReservationId = @ReservationId;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.Query<ReservationRoom>(sql, new { ReservationId = reservationId }).AsList();
    }

    // metod för att checka in ett rum i en viss reservation
    // returnar true om uppdateringen lyckades, annars false
    public bool CheckInRoom(int reservationId, DateTime actualArriveDate)
    {
        const string sql = """
            UPDATE ReservationRoom
            SET ActualArrivalDate = @ActualArrivalDate
            WHERE ReservationId = @ReservationId;
            """;

        using var connection = new MySqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { ReservationId = reservationId, ActualArrivalDate = actualArriveDate });

        return rowsAffected > 0;
    }

    // metod för att checka ut ett rum i en viss reservation
    // returnerar true om uppdateringen lyckades, annars false
    public bool CheckOutRoom(int reservationId, DateTime actualDepartureDate)
    {
        const string sql = """
            UPDATE ReservationRoom
            SET ActualDepartureDate = @ActualDepartureDate
            WHERE ReservationId = @ReservationId;
            """;

        using var connection = new MySqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { ReservationId = reservationId, ActualDepartureDate = actualDepartureDate });

        return rowsAffected > 0;
    }

    // metod för att hämta en reservation baserat på dess ID
    public Reservation? GetReservationById(int reservationId)
    {
        const string sql = "SELECT * FROM Reservation WHERE Id = @ReservationId;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingleOrDefault<Reservation>(sql, new { ReservationId = reservationId });
    }
}