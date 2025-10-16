using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystemUI.Models
{
    public class TaskModel
    {
        public enum TaskStatus
        {
            Todo,
            InProgress,
            Done
        }

        public enum TaskPriority
        {
            Low,
            Medium,
            High
        }

        public class TaskDto
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }
            public TaskStatus Status { get; set; }
            public TaskPriority Priority { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime? DueDate { get; set; }
        }

        public class CreateTaskDto
        {
            [Required(ErrorMessage = "Title is required")]
            [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
            public string Title { get; set; } = string.Empty;

            [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string? Description { get; set; }

            [Required(ErrorMessage = "Status is required")]
            public TaskStatus Status { get; set; }

            [Required(ErrorMessage = "Priority is required")]
            public TaskPriority Priority { get; set; }

            public DateTime? DueDate { get; set; }
        }

        public class UpdateTaskDto
        {
            [Required(ErrorMessage = "Title is required")]
            [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
            public string Title { get; set; } = string.Empty;

            [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string? Description { get; set; }

            [Required(ErrorMessage = "Status is required")]
            public TaskStatus Status { get; set; }

            [Required(ErrorMessage = "Priority is required")]
            public TaskPriority Priority { get; set; }

            public DateTime? DueDate { get; set; }
        }

        public class PaginatedResult<T>
        {
            public List<T> Items { get; set; } = new();
            public int TotalCount { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
            public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        }
    }
}
