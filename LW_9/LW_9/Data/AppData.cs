using YourProject.Models;

namespace YourProject.Data;

public class AppData
{
    public List<TodoItem> Todos { get; set; } = new()
    {
        new TodoItem { Id = 1, Name = "Learn Minimal API", IsComplete = true },
        new TodoItem { Id = 2, Name = "Write report", IsComplete = false }
    };

    public List<User> Users { get; set; } = new()
    {
        new User { Id = 1, Name = "Anna", Email = "anna@example.com" },
        new User { Id = 2, Name = "Mark", Email = "mark@example.com" }
    };

    public List<Category> Categories { get; set; } = new()
    {
        new Category { Id = 1, Title = "Work" },
        new Category { Id = 2, Title = "Personal" }
    };
}
