using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Data.Entities;
using TodoApi.Models.Tasks;

namespace TodoApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    private static DateTime? NormalizeToUtc(DateTime? value)
    {
        if (value is not DateTime dt)
            return null;

        return dt.Kind switch
        {
            DateTimeKind.Utc => dt,
            DateTimeKind.Local => dt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
        };
    }

    public async Task<List<TaskDto>> ListAsync(Guid currentUserId)
    {
        return await _db.Tasks
            .AsNoTracking()
            .Where(t => t.Owner!.PublicId == currentUserId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => TaskDto.FromEntity(t))
            .ToListAsync();
    }

    public async Task<TaskDto?> GetAsync(Guid currentUserId, int taskId)
    {
        var task = await _db.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Owner!.PublicId == currentUserId);

        return task is null ? null : TaskDto.FromEntity(task);
    }

    public async Task<TaskDto> CreateAsync(Guid currentUserId, CreateTaskRequest request)
    {
        var ownerId = await _db.Users
            .Where(u => u.PublicId == currentUserId)
            .Select(u => u.Id)
            .FirstAsync();

        var now = DateTime.UtcNow;

        var task = new TodoTask
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Description = request.Description,
            DueDateUtc = NormalizeToUtc(request.DueDateUtc),
            IsComplete = false,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        return TaskDto.FromEntity(task);
    }

    public async Task<TaskDto?> UpdateAsync(Guid currentUserId, int taskId, UpdateTaskRequest request)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Owner!.PublicId == currentUserId);

        if (task is null)
            return null;

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.DueDateUtc = NormalizeToUtc(request.DueDateUtc);
        task.IsComplete = request.IsComplete;
        task.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return TaskDto.FromEntity(task);
    }

    public async Task<bool> DeleteAsync(Guid currentUserId, int taskId)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Owner!.PublicId == currentUserId);

        if (task is null)
            return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return true;
    }
}
