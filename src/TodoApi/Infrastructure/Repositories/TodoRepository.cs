using Microsoft.EntityFrameworkCore;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Interfaces;
using TodoApi.Infrastructure.Data;

namespace TodoApi.Infrastructure.Repositories;

public class TodoRepository(AppDbContext db) : ITodoRepository
{
    public async Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Todos
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TodoItem> CreateAsync(TodoItem item, CancellationToken cancellationToken = default)
    {
        db.Todos.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<TodoItem?> UpdateAsync(int id, TodoItem item, CancellationToken cancellationToken = default)
    {
        var existing = await db.Todos.FindAsync([id], cancellationToken);
        if (existing is null) return null;

        existing.Title = item.Title;
        existing.Description = item.Description;
        existing.IsComplete = item.IsComplete;
        existing.CompletedAt = item.IsComplete ? DateTime.UtcNow : null;

        await db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await db.Todos.FindAsync([id], cancellationToken);
        if (item is null) return false;

        db.Todos.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
