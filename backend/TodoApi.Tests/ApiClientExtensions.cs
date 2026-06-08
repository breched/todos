using System.Net.Http.Headers;
using System.Net.Http.Json;
using TodoApi.Models.Auth;
using TodoApi.Models.Tasks;

namespace TodoApi.Tests;

public static class ApiClientExtensions
{
    public static async Task<AuthResponse> RegisterAsync(this HttpClient client, string email, string password = "password123")
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Email = email,
            Password = password
        });

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public static void Authenticate(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static async Task<TaskDto> CreateTaskAsync(this HttpClient client, string title)
    {
        var response = await client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest { Title = title });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TaskDto>())!;
    }
}
