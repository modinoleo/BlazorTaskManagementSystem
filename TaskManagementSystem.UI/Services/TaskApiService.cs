
using System.Net.Http.Json;
using System.Text.Json;
using static TaskManagementSystemUI.Models.TaskModel;

namespace TaskManagementSystem.UI.Services
{
    public class TaskApiService : ITaskApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public TaskApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<PaginatedResult<TaskDto>> GetTasksAsync(int pageNumber = 1, int pageSize = 10, string? status = null, string? priority = null)
        {
            var query = $"?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(status)) query += $"&status={status}";
            if (!string.IsNullOrEmpty(priority)) query += $"&priority={priority}";

            var response = await _httpClient.GetAsync($"api/tasks{query}");
            response.EnsureSuccessStatusCode();
            try
            {
                var result = await response.Content.ReadFromJsonAsync<PaginatedResult<TaskDto>>(_jsonOptions);
                return result ?? new PaginatedResult<TaskDto>();
            }
            catch (Exception ex)
            {

                throw;
            }
;
        }

        public async Task<TaskDto?> GetTaskByIdAsync(Guid id)
        {
            var response = await _httpClient.GetAsync($"api/tasks/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/tasks", createTaskDto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
            return result!;
        }

        public async Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto updateTaskDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/tasks/{id}", updateTaskDto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
            }
            return null;
        }

        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/tasks/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
