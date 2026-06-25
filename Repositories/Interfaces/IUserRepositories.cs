using WebApplication1.Models;
using WebApplication1.DTOs;

namespace WebApplication1.Repositories.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();

        User GetUserById(int id);

        bool AddUser(User user);

        bool EmailExists(string email);

        bool UserExists(int id);

        UserWithTasksDto GetUserWithTasks(int id);
    }
}