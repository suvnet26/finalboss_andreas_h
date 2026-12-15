using HotelSystem.Core.Models;
namespace HotelSystem.Core.Interfaces;

public interface ICustomerRepository
{
    // method for adding a new customer to the database
    int AddCustomer(Customer customer);

    // method for retrieving a customer by their ID
    Customer? GetCustomerById(int customerId);

    // method for retrieving a customer by their email address
    Customer? GetCustomerByEmail(string email);

    // method for checking if a customer exists based on their email address
    bool CustomerExists(string email);
}