using HotelSystem.Database;
using Dapper;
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
            using var connection = _database.GetConnection();

            string sql = "SELECT id AS Id, name AS Name, phone AS Phone, email AS Email FROM Customer";

            var customers = await connection.QueryAsync<Customer>(sql);

            return customers.ToList();
        }

        public async Task<Customer?> GetCustomerById(int id)
        {
            using var connection = _database.GetConnection();

            await connection.OpenAsync();

            string sql = "SELECT id, name, phone, email FROM Customer WHERE id = @id";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                Customer customer = new Customer();
                customer.Id = reader.GetInt32("id");
                customer.Name = reader.GetString("name");
                customer.Phone = reader.GetString("phone");
                customer.Email = reader.GetString("email");

                return customer;
            }

            return null;
        }

        public async Task AddCustomer(Customer customer)
        {
            using var connection = _database.GetConnection();

            await connection.OpenAsync();

            string sql = "INSERT INTO Customer (name, phone, email) VALUES (@name, @phone, @email)";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@name", customer.Name);
            command.Parameters.AddWithValue("@phone", customer.Phone);
            command.Parameters.AddWithValue("@email", customer.Email);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateCustomer(Customer customer)
        {
            using var connection = _database.GetConnection();

            await connection.OpenAsync();

            string sql = "UPDATE Customer SET name = @name, phone = @phone, email = @email WHERE id = @id";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", customer.Id);
            command.Parameters.AddWithValue("@name", customer.Name);
            command.Parameters.AddWithValue("@phone", customer.Phone);
            command.Parameters.AddWithValue("@email", customer.Email);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteCustomer(int id)
        {
            using var connection = _database.GetConnection();
            await connection.OpenAsync();
            string sql = "DELETE FROM Customer WHERE id = @id";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}