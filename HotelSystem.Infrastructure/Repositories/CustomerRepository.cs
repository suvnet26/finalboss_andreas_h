using Dapper;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
using MySql.Data.MySqlClient;

namespace HotelSystem.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly string _connectionString;

    public CustomerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // method för att lägga till en ny kund i databasen
    // returnar det nya kundens ID
    public int AddCustomer(Customer customer)
    {
        const string sql = """
            INSERT INTO Customer (FirstName, LastName, Email, PhoneNumber)
            VALUES (@FirstName, @LastName, @Email, @PhoneNumber);
            """;

        using var connection = new MySqlConnection(_connectionString);
        connection.Execute(sql, customer);
        return connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
    }

    // metod för att hämta en kund baserat på deras ID, returnar null om kunden inte finns,
    // annars returnar den kundobjektet
    public Customer? GetCustomerById(int customerId)
    {
        const string sql = "SELECT * FROM Customer WHERE Id = @CustomerId;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingleOrDefault<Customer>(sql, new { CustomerId = customerId });
    }

    // metod för att hämta en kund baserat på deras email, returnar null om kunden inte finns,
    // annars returnar den kundobjektet
    public Customer? GetCustomerByEmail(string email)
    {
        const string sql = "SELECT * FROM Customer WHERE Email = @Email;";
        using var connection = new MySqlConnection(_connectionString);
        return connection.QuerySingleOrDefault<Customer>(sql, new { Email = email });
    }

    // metod för att kolla om en kund finns baserat på deras email, returnar true om kunden finns, annars false
    public bool CustomerExists(string email)
    {
        const string sql = "SELECT COUNT(1) FROM Customer WHERE Email = @Email;";
        using var connection = new MySqlConnection(_connectionString);
        int count = connection.QuerySingle<int>(sql, new { Email = email });
        return count > 0;
    }
}