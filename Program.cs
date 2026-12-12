using HotelSystem.Database;
using HotelSystem.Repositories;

var database = new DatabaseConnection();
var customerRepository = new CustomerRepository(database);

try
{
    var customers = await customerRepository.GetAllCustomers();

    foreach (var customer in customers)
    {
        Console.WriteLine($"ID: {customer.Id}");
        Console.WriteLine($"Name: {customer.Name}");
        Console.WriteLine($"Phone: {customer.Phone}");
        Console.WriteLine($"Email: {customer.Email}");

        Console.WriteLine("------------------------");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

