namespace TodoApi.Data.Entities;

public class User
{

    public int Id { get; set; }

    public Guid PublicId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
