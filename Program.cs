var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

var tasks = new List<TaskItem>
{
    new(1, "Подготовить отчёт по практике", "Учёба", "2026-06-25", false),
    new(2, "Сделать скриншоты приложения", "Учёба", "2026-06-26", false),
    new(3, "Подготовиться к защите", "Учёба", "2026-06-27", true)
};

var nextId = tasks.Max(task => task.Id) + 1;

app.MapGet("/", () => Results.Ok(new
{
    service = "Smart Study Planner API",
    status = "running"
}));

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/tasks", () => Results.Ok(tasks.OrderBy(task => task.Deadline)));

app.MapPost("/tasks", (CreateTaskRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Название задачи обязательно." });
    }

    var task = new TaskItem(
        nextId++,
        request.Title.Trim(),
        string.IsNullOrWhiteSpace(request.Category) ? "Без категории" : request.Category.Trim(),
        request.Deadline,
        false);

    tasks.Add(task);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPatch("/tasks/{id:int}/complete", (int id) =>
{
    var index = tasks.FindIndex(task => task.Id == id);
    if (index < 0)
    {
        return Results.NotFound(new { error = "Задача не найдена." });
    }

    var current = tasks[index];
    var updated = current with { IsCompleted = true };
    tasks[index] = updated;

    return Results.Ok(updated);
});

app.MapDelete("/tasks/{id:int}", (int id) =>
{
    var task = tasks.FirstOrDefault(task => task.Id == id);
    if (task is null)
    {
        return Results.NotFound(new { error = "Задача не найдена." });
    }

    tasks.Remove(task);
    return Results.NoContent();
});

app.Run();

public record TaskItem(
    int Id,
    string Title,
    string Category,
    string Deadline,
    bool IsCompleted);

public record CreateTaskRequest(
    string Title,
    string Category,
    string Deadline);
