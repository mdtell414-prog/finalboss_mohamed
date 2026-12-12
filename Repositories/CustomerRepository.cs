using HotelSystem.Database;
using HotelSystem.Models;
using MySqlConnector;

namespace HotelSystem.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DatabaseConnection _database;

        public CustomerRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<List<Customer>> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using var connection = _database.GetConnection();

            await connection.OpenAsync();

            string sql = "SELECT id, name, phone, email FROM Customer";
            using var command = new MySqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Customer customer = new Customer();
                customer.Id = reader.GetInt32("id");
                customer.Name = reader.GetString("name");
                customer.Phone = reader.GetString("phone");
                customer.Email = reader.GetString("email");
                customers.Add(customer);
            }
            return customers;
        }
    }
}