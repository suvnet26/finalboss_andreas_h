using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

namespace HotelSystem.Core.Services;

public class CustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    // metod för att skapa ny kund, returnar kund id
    public int CreateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FirstName))
            throw new ArgumentException("First name is required.");

        if (string.IsNullOrWhiteSpace(customer.LastName))
            throw new ArgumentException("Last name is required.");

        if (string.IsNullOrWhiteSpace(customer.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
            throw new ArgumentException("Phone number is required.");

        if (_customerRepository.CustomerExists(customer.Email))
            throw new InvalidOperationException("A customer with that email already exists.");

        return _customerRepository.AddCustomer(customer);
    }

    // metod för att hämta kund via email
    public Customer? GetCustomerByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        return _customerRepository.GetCustomerByEmail(email);
    }

    public Customer? GetCustomerById(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("Customer ID must be greater than zero.");

        return _customerRepository.GetCustomerById(customerId);
    }
}