using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var tasks = new ConcurrentDictionary<int, TaskItem>();
var nextId = 0;

app.MapGet("/tasks", () => tasks.Values.OrderBy(t => t.Id));

app.MapPost("/tasks", (NewTask input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
        return Results.BadRequest(new { error = "title is required" });

    var id = Interlocked.Increment(ref nextId);
    var task = new TaskItem(id, input.Title.Trim(), false);
    tasks[id] = task;
    return Results.Created($"/tasks/{id}", task);
});

app.MapPut("/tasks/{id:int}/done", (int id) =>
{
    if (!tasks.TryGetValue(id, out var task))
        return Results.NotFound();

    var done = task with { Done = true };
    tasks[id] = done;
    return Results.Ok(done);
});

app.Run();

record NewTask(string? Title);
record TaskItem(int Id, string Title, bool Done);
