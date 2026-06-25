using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUsers();

        User GetUserById(int id);

        ApiResponse<string> AddUser(CreateUserDto dto);

        UserWithTasksDto GetUserWithTasks(int id);
    }
}