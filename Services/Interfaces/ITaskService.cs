using WebApplication1.DTOs;

namespace WebApplication1.Services.Interfaces
{
    public interface ITaskService
    {
        List<TaskItemResponseDto> GetAllTasks();

        TaskItemResponseDto GetTaskById(int id);

        List<TaskItemResponseDto> SearchTasks(string keyword);

        ApiResponse<string> AddTask(CreateTaskItemDto dto);

        ApiResponse<string> UpdateTask(int id,
                                       UpdateTaskItemDto dto);

        ApiResponse<string> DeleteTask(int id);

        ApiResponse<string> ChangeStatus(int id,
                                         ChangeStatusDto dto);
    }
}