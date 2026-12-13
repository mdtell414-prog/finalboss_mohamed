using HotelSystem.Database;
using HotelSystem.Models;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();
var customerRepository = new CustomerRepository(database);
var customerService = new CustomerService(customerRepository);

try
{
    var customers = await customerService.GetAllCustomers();

    foreach (var customer in customers)
    {
        if (customer.Email == "john.doe@example.com")
        {
            Console.WriteLine($"ID: {customer.Id}");
            Console.WriteLine($"Name: {customer.Name}");
            Console.WriteLine($"Phone: {customer.Phone}");
            Console.WriteLine($"Email: {customer.Email}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}