using Microsoft.Data.SqlClient;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
namespace WebApplication1.Repositories.Implementation
{
   


    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new();

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = "SELECT UserId, UserName, Email FROM Users";

            SqlCommand cmd = new SqlCommand(sql, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString()
                });
            }

            return users;
        }

        public User GetUserById(int id)
        {
            User user = null;

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                "SELECT UserId,UserName,Email FROM Users WHERE UserId=@Id";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString()
                };
            }

            return user;
        }

        public bool AddUser(User user)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                @"INSERT INTO Users(UserName,Email)
                  VALUES(@UserName,@Email)";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@Email", user.Email);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EmailExists(string email)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                "SELECT COUNT(*) FROM Users WHERE Email=@Email";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Email", email);

            con.Open();

            int count = (int)cmd.ExecuteScalar();

            return count > 0;
        }

        public bool UserExists(int id)
        {
            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql =
                "SELECT COUNT(*) FROM Users WHERE UserId=@Id";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            int count = (int)cmd.ExecuteScalar();

            return count > 0;
        }

        public UserWithTasksDto GetUserWithTasks(int id)
        {
            UserWithTasksDto dto = null;

            using SqlConnection con =
                new SqlConnection(_connectionString);

            string sql = @"
            SELECT u.UserId,u.UserName,u.Email,
                   t.TaskId,t.Title,t.Description,
                   t.Status,t.CreatedDate
            FROM Users u
            LEFT JOIN Tasks t
            ON u.UserId=t.UserId
            WHERE u.UserId=@Id";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (dto == null)
                {
                    dto = new UserWithTasksDto
                    {
                        UserId =
                            Convert.ToInt32(reader["UserId"]),
                        UserName =
                            reader["UserName"].ToString(),
                        Email =
                            reader["Email"].ToString()
                    };
                }

                if (reader["TaskId"] != DBNull.Value)
                {
                    dto.Tasks.Add(new TaskItemResponseDto
                    {
                        TaskId =
                            Convert.ToInt32(reader["TaskId"]),
                        Title =
                            reader["Title"].ToString(),
                        Description =
                            reader["Description"].ToString(),
                        Status =
                            reader["Status"].ToString(),
                        CreatedDate =
                            Convert.ToDateTime(reader["CreatedDate"]),
                        UserId = dto.UserId,
                        UserName = dto.UserName
                    });
                }
            }

            return dto;
        }
    }
}