
using static TaskManagementSystemUI.Models.TaskModel;

namespace TaskManagementSystem.UI.Services
{
    public interface ITaskApiService
    {
        Task<PaginatedResult<TaskDto>> GetTasksAsync(int pageNumber = 1, int pageSize = 10, string? status = null, string? priority = null);
        Task<TaskDto?> GetTaskByIdAsync(Guid id);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(Guid id);
    }
}
