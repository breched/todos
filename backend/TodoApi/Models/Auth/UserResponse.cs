namespace TodoApi.Models.Auth;

public class UserResponse
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;
}
