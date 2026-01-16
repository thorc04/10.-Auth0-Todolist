using TodoWebApp.Models;

namespace TodoWebApp.Services;

public interface ITodoService
{
    Task<IReadOnlyList<TodoItem>?> GetAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task<TodoItem?> CreateAsync(TodoItem item);
    Task UpdateAsync(TodoItem item);
    Task DeleteAsync(int id);
}
