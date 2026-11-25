using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class TasksTests
{
    private static HttpClient NewClient() =>
        new WebApplicationFactory<Program>().CreateClient();

    [Fact]
    public async Task Create_task_returns_201()
    {
        var response = await NewClient().PostAsJsonAsync("/tasks", new { title = "Write the script" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Empty_title_returns_400()
    {
        var response = await NewClient().PostAsJsonAsync("/tasks", new { title = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Mark_existing_task_as_done_returns_200()
    {
        var client = NewClient();
        await client.PostAsJsonAsync("/tasks", new { title = "Write the script" });

        var response = await client.PutAsync("/tasks/1/done", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Mark_missing_task_as_done_returns_404()
    {
        var response = await NewClient().PutAsync("/tasks/99/done", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
