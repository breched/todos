using System.Security.Claims;

namespace TodoApi.Helpers;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(value) || !Guid.TryParse(value, out var userId))
            throw new InvalidOperationException("The current request does not contain a valid user id.");

        return userId;
    }
}
