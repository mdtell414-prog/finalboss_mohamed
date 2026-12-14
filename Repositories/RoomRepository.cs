using HotelSystem.Database;
using HotelSystem.Models;
using MySqlConnector;

namespace HotelSystem.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly DatabaseConnection _database;

        public RoomRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<List<Room>> GetAllRooms()
        {
            var rooms = new List<Room>();
            using var connection = _database.GetConnection();
            await connection.OpenAsync();

            const string query = @"SELECT 
            Room.id,
            Room.room_number,
            Room.room_type_id,
            Room.is_active,
            RoomType.type_name,
            RoomType.standard_price,
            RoomType.capacity
            FROM Room
            JOIN RoomType ON Room.room_type_id = RoomType.id";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                rooms.Add(new Room
                {
                    Id = reader.GetInt32("id"),
                    RoomNumber = reader.GetString("room_number"),
                    RoomTypeId = reader.GetInt32("room_type_id"),
                    IsActive = reader.GetBoolean("is_active"),
                    RoomTypeName = reader.GetString("type_name"),
                    StandardPrice = reader.GetDecimal("standard_price"),
                    Capacity = reader.GetInt32("capacity")
                });
            }
            return rooms;
        }

        public async Task<Room?> GetRoomById(int id)
        {
            using var connection = _database.GetConnection();
            await connection.OpenAsync();

            const string query = @"SELECT 
            Room.id,
            Room.room_number,
            Room.room_type_id,
            Room.is_active,
            RoomType.type_name,
            RoomType.standard_price,
            RoomType.capacity
            FROM Room
            JOIN RoomType ON Room.room_type_id = RoomType.id
            WHERE Room.id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Room
                {
                    Id = reader.GetInt32("id"),
                    RoomNumber = reader.GetString("room_number"),
                    RoomTypeId = reader.GetInt32("room_type_id"),
                    IsActive = reader.GetBoolean("is_active"),
                    RoomTypeName = reader.GetString("type_name"),
                    StandardPrice = reader.GetDecimal("standard_price"),
                    Capacity = reader.GetInt32("capacity")
                };
            }

            return null;
        }

        public async Task AddRoom(Room room)
        {
            using var connection = _database.GetConnection();
            await connection.OpenAsync();

            const string query = "INSERT INTO Room (room_number, room_type_id, is_active) VALUES (@room_number, @room_type_id, @is_active)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@room_number", room.RoomNumber);
            command.Parameters.AddWithValue("@room_type_id", room.RoomTypeId);
            command.Parameters.AddWithValue("@is_active", room.IsActive);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateRoom(Room room)
        {
            using var connection = _database.GetConnection();
            await connection.OpenAsync();

            const string query = "UPDATE Room SET room_number = @room_number, room_type_id = @room_type_id, is_active = @is_active WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", room.Id);
            command.Parameters.AddWithValue("@room_number", room.RoomNumber);
            command.Parameters.AddWithValue("@room_type_id", room.RoomTypeId);
            command.Parameters.AddWithValue("@is_active", room.IsActive);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteRoom(int id)
        {
            using var connection = _database.GetConnection();
            await connection.OpenAsync();

            const string query = "DELETE FROM Room WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}