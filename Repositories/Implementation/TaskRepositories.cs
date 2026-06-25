using Microsoft.Data.SqlClient;
using WebApplication1.DTOs;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories.Implementation
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        public List<TaskItemResponseDto> GetAllTasks()
        {
            List<TaskItemResponseDto> tasks = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u
                ON t.UserId = u.UserId";

            SqlCommand cmd = new SqlCommand(sql, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(new TaskItemResponseDto
                {
                    TaskId = Convert.ToInt32(reader["TaskId"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    Status = reader["Status"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString()
                });
            }

            return tasks;
        }

        public TaskItemResponseDto GetTaskById(int id)
        {
            TaskItemResponseDto task = null;

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u
                ON t.UserId = u.UserId
                WHERE t.TaskId = @Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                task = new TaskItemResponseDto
                {
                    TaskId = Convert.ToInt32(reader["TaskId"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    Status = reader["Status"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString()
                };
            }

            return task;
        }

        public List<TaskItemResponseDto> SearchTasks(string keyword)
        {
            List<TaskItemResponseDto> tasks = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u
                ON t.UserId = u.UserId
                WHERE t.Title LIKE @Title";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Title", "%" + keyword + "%");

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(new TaskItemResponseDto
                {
                    TaskId = Convert.ToInt32(reader["TaskId"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    Status = reader["Status"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString()
                });
            }

            return tasks;
        }

        public bool AddTask(CreateTaskItemDto dto)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO Tasks
                (Title, Description, Status, UserId)
                VALUES
                (@Title, @Description, @Status, @UserId)";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Title", dto.Title);
            cmd.Parameters.AddWithValue("@Description", dto.Description);
            cmd.Parameters.AddWithValue("@Status", dto.Status);
            cmd.Parameters.AddWithValue("@UserId", dto.UserId);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateTask(int id, UpdateTaskItemDto dto)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
                UPDATE Tasks
                SET Title = @Title,
                    Description = @Description,
                    Status = @Status,
                    UserId = @UserId
                WHERE TaskId = @Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Title", dto.Title);
            cmd.Parameters.AddWithValue("@Description", dto.Description);
            cmd.Parameters.AddWithValue("@Status", dto.Status);
            cmd.Parameters.AddWithValue("@UserId", dto.UserId);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteTask(int id)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = "DELETE FROM Tasks WHERE TaskId = @Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ChangeStatus(int id, string status)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                "UPDATE Tasks SET Status = @Status WHERE TaskId = @Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool TaskExists(int id)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                "SELECT COUNT(*) FROM Tasks WHERE TaskId = @Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            int count = (int)cmd.ExecuteScalar();

            return count > 0;
        }
    }
}