using WebApplication1.DTOs;

namespace WebApplication1.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        List<TaskItemResponseDto> GetAllTasks();

        TaskItemResponseDto GetTaskById(int id);

        List<TaskItemResponseDto> SearchTasks(string keyword);

        bool AddTask(CreateTaskItemDto dto);

        bool UpdateTask(int id, UpdateTaskItemDto dto);

        bool DeleteTask(int id);

        bool ChangeStatus(int id, string status);

        bool TaskExists(int id);
    }
}