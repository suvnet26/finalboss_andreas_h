using HotelSystem.Core.Models;
namespace HotelSystem.Core.Interfaces;

public interface ICustomerRepository
{
    int AddCustomer(Customer customer);
    Customer? GetCustomerById(int customerId);
    Customer? GetCustomerByEmail(string email);
    bool CustomerExists(string email);
}