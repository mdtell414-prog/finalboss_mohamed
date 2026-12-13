using HotelSystem.Database;
using HotelSystem.Repositories;
using HotelSystem.Services;

var database = new DatabaseConnection();
var customerRepository = new CustomerRepository(database);
var customerService = new CustomerService(customerRepository);

try
{
    int customerId = 1;
    var customer = await customerRepository.GetCustomerById(customerId);

    if (customer != null)
    {
        Console.WriteLine($"ID: {customer.Id}");
        Console.WriteLine($"Name: {customer.Name}");
        Console.WriteLine($"Phone: {customer.Phone}");
        Console.WriteLine($"Email: {customer.Email}");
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

