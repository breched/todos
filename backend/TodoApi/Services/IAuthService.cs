using TodoApi.Models.Auth;

namespace TodoApi.Services;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(string email, string password);

    Task<AuthResponse?> LoginAsync(string email, string password);

    Task<UserResponse?> GetUserAsync(Guid publicId);
}
