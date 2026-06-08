using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TodoApi.Data;
using TodoApi.Data.Entities;
using TodoApi.Helpers;
using TodoApi.Models.Auth;

namespace TodoApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly JwtOptions _jwtOptions;

    public AuthService(AppDbContext db, IPasswordHasher passwordHasher, IOptions<JwtOptions> jwtOptions)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public async Task<RegisterResult> RegisterAsync(string email, string password)
    {
        var normalizedEmail = NormalizeEmail(email);

        var emailInUse = await _db.Users.AnyAsync(u => u.Email == normalizedEmail);
        if (emailInUse)
            return RegisterResult.Failure("Email is already in use.");

        var user = new User
        {
            PublicId = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(password),
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return RegisterResult.Failure("Email is already in use.");
        }

        return RegisterResult.Success(BuildAuthResponse(user));
    }

    public async Task<AuthResponse?> LoginAsync(string email, string password)
    {
        var normalizedEmail = NormalizeEmail(email);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        if (user is null)
            return null;

        return _passwordHasher.Verify(password, user.PasswordHash) ? BuildAuthResponse(user) : null;
    }

    public async Task<UserResponse?> GetUserAsync(Guid publicId)
    {
        return await _db.Users
            .Where(u => u.PublicId == publicId)
            .Select(u => new UserResponse { UserId = u.PublicId, Email = u.Email })
            .FirstOrDefaultAsync();
    }

    private AuthResponse BuildAuthResponse(User user) => new()
    {
        UserId = user.PublicId,
        Email = user.Email,
        Token = GenerateToken(user.PublicId)
    };

    private string GenerateToken(Guid userId)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtOptions.Secret);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }
}
