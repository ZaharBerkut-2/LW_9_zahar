using YourProject.Data;
using YourProject.Models;

namespace YourProject.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app, AppData data)
    {
        var group = app.MapGroup("/todos");

        group.MapGet("/", () => Results.Ok(data.Todos));

        group.MapGet("/{id:int}", (int id) =>
        {
            var todo = data.Todos.FirstOrDefault(t => t.Id == id);
            return todo is not null ? Results.Ok(todo) : Results.NotFound();
        });

        group.MapPost("/", (TodoItem newTodo) =>
        {
            if (string.IsNullOrWhiteSpace(newTodo.Name))
                return Results.BadRequest("Name cannot be empty.");

            newTodo.Id = data.Todos.Max(t => t.Id) + 1;
            data.Todos.Add(newTodo);
            return Results.Created($"/todos/{newTodo.Id}", newTodo);
        });

        group.MapPut("/{id:int}", (int id, TodoItem updated) =>
        {
            var todo = data.Todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return Results.NotFound();

            todo.Name = updated.Name;
            todo.IsComplete = updated.IsComplete;
            return Results.Ok(todo);
        });

        group.MapDelete("/{id:int}", (int id) =>
        {
            var todo = data.Todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return Results.NotFound();

            data.Todos.Remove(todo);
            return Results.NoContent();
        });
    }
}
