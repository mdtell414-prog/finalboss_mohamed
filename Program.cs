using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();
var customerRepository = new CustomerRepository(database);
var customerService = new CustomerService(customerRepository);

try
{
    var customer = await customerService.GetCustomerById(4);

    if (customer == null)
    {
        Console.WriteLine("Customer not found. Deletion confirmed!");
    }
    else
    {
        Console.WriteLine("Customer still exists.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}