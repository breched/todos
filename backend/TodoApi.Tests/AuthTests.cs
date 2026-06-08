using System.Net;
using System.Net.Http.Json;
using TodoApi.Helpers;
using TodoApi.Models.Auth;

namespace TodoApi.Tests;

public class AuthTests : IClassFixture<TodoApiFactory>
{
    private readonly TodoApiFactory _factory;

    public AuthTests(TodoApiFactory factory)
    {
        _factory = factory;
    }
    
    [Fact]
    public async Task Duplicate_email_registration_is_rejected()
    {
        var client = _factory.CreateClient();
        var email = $"dupe-{Guid.NewGuid():N}@example.com";

        await client.RegisterAsync(email);

        var second = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Email = email,
            Password = "password123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        var body = await second.Content.ReadFromJsonAsync<ErrorResult>();
        Assert.Contains(body!.Errors, e => e.Contains("in use", StringComparison.OrdinalIgnoreCase));
    }

}
