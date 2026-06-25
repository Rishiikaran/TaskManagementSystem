using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;
namespace WebApplication1.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public User GetUserById(int id)
        {
            return _userRepository.GetUserById(id);
        }

        public UserWithTasksDto GetUserWithTasks(int id)
        {
            return _userRepository.GetUserWithTasks(id);
        }

        public ApiResponse<string> AddUser(CreateUserDto dto)
        {
            var response = new ApiResponse<string>();

            // Validation
            if (string.IsNullOrWhiteSpace(dto.UserName))
            {
                response.Success = false;
                response.Message = "Validation failed";
                response.Errors.Add("UserName is required.");
                return response;
            }

            if (dto.UserName.Length > 100)
            {
                response.Success = false;
                response.Message = "Validation failed";
                response.Errors.Add("UserName cannot exceed 100 characters.");
                return response;
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                response.Success = false;
                response.Message = "Validation failed";
                response.Errors.Add("Email is required.");
                return response;
            }

            if (_userRepository.EmailExists(dto.Email))
            {
                response.Success = false;
                response.Message = "Validation failed";
                response.Errors.Add("Email already exists.");
                return response;
            }

            User user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            bool result = _userRepository.AddUser(user);

            response.Success = result;
            response.Message = result
                ? "User created successfully."
                : "Failed to create user.";

            return response;
        }
    }
}

