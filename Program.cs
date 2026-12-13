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

    if (customer != null)
    {
        customer.Name = "John Doe Updated";
        customer.Phone = "0700005555";

        await customerService.UpdateCustomer(customer);

        var updatedCustomer = await customerService.GetCustomerById(4);

        Console.WriteLine($"ID: {updatedCustomer?.Id}");
        Console.WriteLine($"Name: {updatedCustomer?.Name}");
        Console.WriteLine($"Phone: {updatedCustomer?.Phone}");
        Console.WriteLine($"Email: {updatedCustomer?.Email}");
    }
    else
    {
        Console.WriteLine("Customer not found.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}