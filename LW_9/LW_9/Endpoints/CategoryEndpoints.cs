using YourProject.Data;
using YourProject.Models;

namespace YourProject.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app, AppData data)
    {
        var group = app.MapGroup("/categories");

        group.MapGet("/", () => Results.Ok(data.Categories));

        group.MapGet("/{id:int}", (int id) =>
        {
            var cat = data.Categories.FirstOrDefault(c => c.Id == id);
            return cat is not null ? Results.Ok(cat) : Results.NotFound();
        });

        group.MapPost("/", (Category category) =>
        {
            if (string.IsNullOrWhiteSpace(category.Title))
                return Results.BadRequest("Category title cannot be empty.");

            category.Id = data.Categories.Max(c => c.Id) + 1;
            data.Categories.Add(category);

            return Results.Created($"/categories/{category.Id}", category);
        });

        group.MapPut("/{id:int}", (int id, Category updated) =>
        {
            var cat = data.Categories.FirstOrDefault(c => c.Id == id);
            if (cat is null) return Results.NotFound();

            cat.Title = updated.Title;
            return Results.Ok(cat);
        });

        group.MapDelete("/{id:int}", (int id) =>
        {
            var cat = data.Categories.FirstOrDefault(c => c.Id == id);
            if (cat is null) return Results.NotFound();

            data.Categories.Remove(cat);
            return Results.NoContent();
        });
    }
}
