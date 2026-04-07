using TodoApi.Domain.Entities;

namespace TodoApi.Domain.Interfaces;

public interface ITodoRepository
{
    Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoItem> CreateAsync(TodoItem item, CancellationToken cancellationToken = default);
    Task<TodoItem?> UpdateAsync(int id, TodoItem item, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
