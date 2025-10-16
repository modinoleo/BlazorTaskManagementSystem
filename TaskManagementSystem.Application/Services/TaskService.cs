using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskItemRepository _repository;
        public TaskService(ITaskItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            await Task.Delay(100); // Simulate async operation
            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                Status = createTaskDto.Status,
                Priority = createTaskDto.Priority,
                CreatedDate = DateTime.UtcNow,
                DueDate = createTaskDto.DueDate
            };
            await _repository.AddAsync(task);

            return task;
        }

        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            await Task.Delay(50); // Simulate async operation
            var task = await _repository.GetByIdAsync(id, CancellationToken.None);

            if (task == null) return false;

            await _repository.DeleteAsync(task);
            return true;
        }

        public async Task<TaskItem?> GetTaskByIdAsync(Guid id)
        {
            await Task.Delay(50); // Simulate async operation
            return await _repository.FirstOrDefaultAsync(a => a.Id == id);
            //return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public async Task<PaginatedResult<TaskItem>> GetTasksAsync(int pageNumber, int pageSize, string? status = null, string? priority = null)
        {
            await Task.Delay(100); // Simulate async operation
            return await _repository.GetPaginatedTasksAsync(status, priority, pageNumber, pageSize);
        }

        public async Task<TaskItem?> UpdateTaskAsync(Guid id, UpdateTaskDto updateTaskDto)
        {
            await Task.Delay(100); // Simulate async operation
            var task = await _repository.GetByIdAsync(id, CancellationToken.None);
            if (task == null) return null;

            task.Title = updateTaskDto.Title;
            task.Description = updateTaskDto.Description;
            task.Status = updateTaskDto.Status;
            task.Priority = updateTaskDto.Priority;
            task.DueDate = updateTaskDto.DueDate;
            await _repository.UpdateAsync(task, CancellationToken.None);
            return task;
        }
    }
}
