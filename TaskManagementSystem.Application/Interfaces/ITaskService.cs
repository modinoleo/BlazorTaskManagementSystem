using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface ITaskService
    {
        Task<PaginatedResult<TaskItem>> GetTasksAsync(int pageNumber, int pageSize, string? status = null, string? priority = null);
        Task<TaskItem?> GetTaskByIdAsync(Guid id);
        Task<TaskItem> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskItem?> UpdateTaskAsync(Guid id, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(Guid id);
    }
}
