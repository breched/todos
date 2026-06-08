using System.Net;
using System.Net.Http.Json;
using TodoApi.Helpers;
using TodoApi.Models.Tasks;

namespace TodoApi.Tests;
public class TaskTests : IClassFixture<TodoApiFactory>
{
    private readonly TodoApiFactory _factory;

    public TaskTests(TodoApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient client, int taskId)> ArrangeUserAWithTask()
    {
        var client = _factory.CreateClient();
        var userA = await client.RegisterAsync($"a-{Guid.NewGuid():N}@example.com");
        client.Authenticate(userA.Token);
        var task = await client.CreateTaskAsync("User A's private task");
        return (client, task.Id);
    }

    private async Task<HttpClient> ArrangeUserWithoutTask()
    {
        var client = _factory.CreateClient();
        var user = await client.RegisterAsync($"v-{Guid.NewGuid():N}@example.com");
        client.Authenticate(user.Token);
        return client;
    }


    private async Task<HttpClient> ArrangeUserB()
    {
        var client = _factory.CreateClient();
        var userB = await client.RegisterAsync($"b-{Guid.NewGuid():N}@example.com");
        client.Authenticate(userB.Token);
        return client;
    }

    [Fact]
    public async Task UserB_cannot_get_userA_task()
    {
        var (_, taskId) = await ArrangeUserAWithTask();
        var userB = await ArrangeUserB();

        var response = await userB.GetAsync($"/api/tasks/{taskId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserB_cannot_update_userA_task()
    {
        var (_, taskId) = await ArrangeUserAWithTask();
        var userB = await ArrangeUserB();

        var response = await userB.PutAsJsonAsync($"/api/tasks/{taskId}", new UpdateTaskRequest
        {
            Title = "Hijacked",
            IsComplete = true
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserB_cannot_delete_userA_task()
    {
        var (userA, taskId) = await ArrangeUserAWithTask();
        var userB = await ArrangeUserB();

        var deleteResponse = await userB.DeleteAsync($"/api/tasks/{taskId}");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);

        var ownerGet = await userA.GetAsync($"/api/tasks/{taskId}");
        Assert.Equal(HttpStatusCode.OK, ownerGet.StatusCode);
    }

    [Fact]
    public async Task List_returns_own_tasks()
    {
        var (_, taskId) = await ArrangeUserAWithTask();
        var userB = await ArrangeUserB();
        await userB.CreateTaskAsync("User B's own task");

        var tasks = await userB.GetFromJsonAsync<List<TaskDto>>("/api/tasks");

        Assert.NotNull(tasks);
        Assert.DoesNotContain(tasks!, t => t.Id == taskId);
        Assert.All(tasks!, t => Assert.Equal("User B's own task", t.Title));
    }

    [Fact]
    public async Task Empty_title_returns_error()
    {
        var client = await ArrangeUserWithoutTask();

        var response = await client.PostAsJsonAsync("/api/tasks", new { title = "   " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResult>();
        Assert.NotNull(body);
        Assert.Contains(body!.Errors, e => e.Contains("Title", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Unparseable_due_date_returns_error()
    {
        var client = await ArrangeUserWithoutTask();

        var response = await client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Has a bad date",
            dueDateUtc = "not-a-date"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResult>();
        Assert.NotNull(body);
        Assert.NotEmpty(body!.Errors);
    }

}
