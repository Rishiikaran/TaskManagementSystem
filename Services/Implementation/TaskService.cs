using WebApplication1.DTOs;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;
namespace WebApplication1.Services.Implementation
{
    
        public class TaskService : ITaskService
        {
            private readonly ITaskRepository _taskRepository;
            private readonly IUserRepository _userRepository;

            public TaskService(
                ITaskRepository taskRepository,
                IUserRepository userRepository)
            {
                _taskRepository = taskRepository;
                _userRepository = userRepository;
            }

            public List<TaskItemResponseDto> GetAllTasks()
            {
                return _taskRepository.GetAllTasks();
            }

            public TaskItemResponseDto GetTaskById(int id)
            {
                return _taskRepository.GetTaskById(id);
            }

            public List<TaskItemResponseDto> SearchTasks(string keyword)
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return _taskRepository.GetAllTasks();

                return _taskRepository.SearchTasks(keyword);
            }

            public ApiResponse<string> AddTask(CreateTaskItemDto dto)
            {
                var response = new ApiResponse<string>();

                if (string.IsNullOrWhiteSpace(dto.Title))
                {
                    response.Success = false;
                    response.Message = "Validation failed";
                    response.Errors.Add("Title is required.");
                    return response;
                }

                if (!_userRepository.UserExists(dto.UserId))
                {
                    response.Success = false;
                    response.Message = "Validation failed";
                    response.Errors.Add("Selected user does not exist.");
                    return response;
                }

                string[] validStatus =
                {
                "Todo",
                "In Progress",
                "Done"
            };

                if (!validStatus.Contains(dto.Status))
                {
                    response.Success = false;
                    response.Message = "Validation failed";
                    response.Errors.Add(
                        "Status must be Todo, In Progress, or Done.");
                    return response;
                }

                bool result = _taskRepository.AddTask(dto);

                response.Success = result;
                response.Message = result
                    ? "Task created successfully."
                    : "Task creation failed.";

                return response;
            }

            public ApiResponse<string> UpdateTask(
                int id,
                UpdateTaskItemDto dto)
            {
                var response = new ApiResponse<string>();

                if (!_taskRepository.TaskExists(id))
                {
                    response.Success = false;
                    response.Message = "Task not found.";
                    return response;
                }

                if (!_userRepository.UserExists(dto.UserId))
                {
                    response.Success = false;
                    response.Message = "Validation failed";
                    response.Errors.Add("User does not exist.");
                    return response;
                }

                bool result = _taskRepository.UpdateTask(id, dto);

                response.Success = result;
                response.Message = result
                    ? "Task updated successfully."
                    : "Task update failed.";

                return response;
            }

            public ApiResponse<string> DeleteTask(int id)
            {
                var response = new ApiResponse<string>();

                if (!_taskRepository.TaskExists(id))
                {
                    response.Success = false;
                    response.Message = "Task not found.";
                    return response;
                }

                bool result = _taskRepository.DeleteTask(id);

                response.Success = result;
                response.Message = result
                    ? "Task deleted successfully."
                    : "Delete failed.";

                return response;
            }

            public ApiResponse<string> ChangeStatus(
                int id,
                ChangeStatusDto dto)
            {
                var response = new ApiResponse<string>();

                if (!_taskRepository.TaskExists(id))
                {
                    response.Success = false;
                    response.Message = "Task not found.";
                    return response;
                }

                string[] validStatus =
                {
                "Todo",
                "In Progress",
                "Done"
            };

                if (!validStatus.Contains(dto.Status))
                {
                    response.Success = false;
                    response.Message = "Invalid status.";
                    return response;
                }

                bool result =
                    _taskRepository.ChangeStatus(id, dto.Status);

                response.Success = result;
                response.Message = result
                    ? "Status updated successfully."
                    : "Status update failed.";

                return response;
            }
        }
    }


