using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using TaskStatus = TaskManagementSystem.Domain.Enums.TaskStatus;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface ITaskItemRepository : IRepository<TaskItem>
    {
        /// <summary>
        /// Get paginated and filtered tasks
        /// </summary>
        Task<PaginatedResult<TaskItem>> GetPaginatedTasksAsync(
            string? status = null,
            string? priority = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = "CreatedDate",
            bool descending = true,
            CancellationToken cancellationToken = default);
    }
}
