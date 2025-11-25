using YourProject.Data;
using YourProject.Models;

namespace YourProject.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app, AppData data)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", () => Results.Ok(data.Users));

        group.MapGet("/{id:int}", (int id) =>
        {
            var user = data.Users.FirstOrDefault(u => u.Id == id);
            return user is not null ? Results.Ok(user) : Results.NotFound();
        });

        group.MapPost("/", (User user) =>
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                return Results.BadRequest("Name cannot be empty.");
            if (!user.Email.Contains("@"))
                return Results.BadRequest("Invalid email.");

            user.Id = data.Users.Max(u => u.Id) + 1;
            data.Users.Add(user);

            return Results.Created($"/users/{user.Id}", user);
        });

        group.MapPut("/{id:int}", (int id, User updatedUser) =>
        {
            var user = data.Users.FirstOrDefault(u => u.Id == id);
            if (user is null) return Results.NotFound();

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return Results.Ok(user);
        });

        group.MapDelete("/{id:int}", (int id) =>
        {
            var user = data.Users.FirstOrDefault(u => u.Id == id);
            if (user is null) return Results.NotFound();

            data.Users.Remove(user);
            return Results.NoContent();
        });
    }
}