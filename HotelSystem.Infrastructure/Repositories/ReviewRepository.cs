using Dapper;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
using MySql.Data.MySqlClient;

namespace HotelSystem.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly string _connectionString;

    public ReviewRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // metod för att lägga till en ny recension
    public int AddReview(Review review)
    {
        if (review == null)
        {
            throw new ArgumentNullException("Review cannot be null.");
        }

        const string insertSql = """
            INSERT INTO Review (Rating, Comment, CreatedAt, ReservationId)
            VALUES (@Rating, @Comment, @CreatedAt, @ReservationId);
            """;

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        connection.Execute(insertSql, review);

        return connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
    }

    // metod för att hämta alla recensinoer
    public List<Review> GetAllReviews()
    {
        const string selectSql = "SELECT * FROM Review;";

        using var connection = new MySqlConnection(_connectionString);

        return connection.Query<Review>(selectSql).ToList();
    }

    // metod för att hämta average rating 
    public decimal? GetAverageRating()
    {
        const string sql = "SELECT AVG(Rating) FROM Review;";

        using var connection = new MySqlConnection(_connectionString);
        
        return connection.ExecuteScalar<decimal>(sql);
    }
}