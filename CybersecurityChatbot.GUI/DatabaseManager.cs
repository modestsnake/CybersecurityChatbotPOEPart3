using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CybersecurityChatbot.GUI
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class DatabaseManager
    {
        private readonly string _connectionString = "Server=localhost;Database=CyberBotDB;Uid=cyberbot;Pwd=password123;";

        public DatabaseManager()
        {
            // Ensure the table exists (though we did it in shell, good practice)
        }

        public bool AddTask(string title, string description, DateTime? reminder)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "INSERT INTO Tasks (Title, Description, ReminderDate) VALUES (@title, @desc, @reminder)";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@reminder", reminder);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Error: {ex.Message}");
                return false;
            }
        }

        public List<TaskItem> GetTasks()
        {
            var tasks = new List<TaskItem>();
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "SELECT Id, Title, Description, ReminderDate, IsCompleted FROM Tasks ORDER BY CreatedAt DESC";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(new TaskItem
                    {
                        Id = reader.GetInt32("Id"),
                        Title = reader.GetString("Title"),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString("Description"),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("ReminderDate")) ? (DateTime?)null : reader.GetDateTime("ReminderDate"),
                        IsCompleted = reader.GetBoolean("IsCompleted")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Error: {ex.Message}");
            }
            return tasks;
        }

        public bool MarkTaskCompleted(int id)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteTask(int id)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "DELETE FROM Tasks WHERE Id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Error: {ex.Message}");
                return false;
            }
        }
    }
}
