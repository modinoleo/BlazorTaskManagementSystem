using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;
using TaskManagementSystem.Infrastructure.Data;

namespace TaskManagementSystem.Infrastructure.Repositories
{
    public class TaskItemRepository : Repository<TaskItem>, ITaskItemRepository
    {
        public TaskItemRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PaginatedResult<TaskItem>> GetPaginatedTasksAsync(string? status = null, string? priority = null, int pageNumber = 1, int pageSize = 10, string? sortBy = "CreatedDate", bool descending = true, CancellationToken cancellationToken = default)
        {
            try
            {
                // Start with all tasks as IQueryable
                var query = _dbSet.AsQueryable();

                // Apply Status filter
                if (!string.IsNullOrEmpty(status) && Enum.TryParse<Domain.Enums.TaskStatus>(status, true, out var statusEnum))
                {
                    query = query.Where(t => t.Status == statusEnum);
                }

                // Apply Priority filter
                if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, true, out var priorityEnum))
                {
                    query = query.Where(t => t.Priority == priorityEnum);
                }

                // Get total count BEFORE pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                query = ApplySorting(query, sortBy, descending);

                // Apply pagination
                var items = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                // Return paginated result
                return new PaginatedResult<TaskItem>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
        /// <summary>
        /// Apply sorting logic
        /// </summary>
        private static IQueryable<TaskItem> ApplySorting(
            IQueryable<TaskItem> query,
            string? sortBy,
            bool descending)
        {
            return sortBy?.ToLower() switch
            {
                "title" => descending
                    ? query.OrderByDescending(t => t.Title)
                    : query.OrderBy(t => t.Title),

                "status" => descending
                    ? query.OrderByDescending(t => t.Status)
                    : query.OrderBy(t => t.Status),

                "priority" => descending
                    ? query.OrderByDescending(t => t.Priority)
                    : query.OrderBy(t => t.Priority),

                "duedate" => descending
                    ? query.OrderByDescending(t => t.DueDate)
                    : query.OrderBy(t => t.DueDate),

                // Default: sort by CreatedDate
                _ => descending
                    ? query.OrderByDescending(t => t.CreatedDate)
                    : query.OrderBy(t => t.CreatedDate)
            };
        }
    }
}
