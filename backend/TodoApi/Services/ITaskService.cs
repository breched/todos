using TodoApi.Models.Tasks;

namespace TodoApi.Services;

public interface ITaskService
{
    Task<List<TaskDto>> ListAsync(Guid currentUserId);

    Task<TaskDto?> GetAsync(Guid currentUserId, int taskId);

    Task<TaskDto> CreateAsync(Guid currentUserId, CreateTaskRequest request);

    Task<TaskDto?> UpdateAsync(Guid currentUserId, int taskId, UpdateTaskRequest request);

    Task<bool> DeleteAsync(Guid currentUserId, int taskId);
}
