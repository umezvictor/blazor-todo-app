using Microsoft.EntityFrameworkCore;
using Shared;

namespace MainWebApp.Database;

public class TodoRepository(ApplicationDbContext _context) : IRepository
{

    public async Task<Guid> CreateAsync(TodoItem TodoItem, CancellationToken cancellationToken)
    {
        var createdTodoItem = await _context.TodoItems.AddAsync(TodoItem);
        await _context.SaveChangesAsync(cancellationToken);

        return createdTodoItem.Entity.TodoItemId;

    }

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken? cancellationToken)
    {
        return await _context.TodoItems.Where(x => x.TodoItemId == id).FirstOrDefaultAsync();
    }

    public async Task<List<TodoItem>> GetTodoItemsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _context.TodoItems.AsNoTracking().ToListAsync(cancellationToken);
        //return await _context.TodoItems.Where(t => t.UserId == userId).AsNoTracking().ToListAsync(cancellationToken);
    }


    public async Task<(List<TodoDto>? Items, int TotalCount)> GetPaginatedTodoItemsAsync(
        int offset,
        string userId,
        CancellationToken cancellationToken)
    {
        int recordsPerPage = 10;

        var query = _context.TodoItems
            //.Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt);

        var totalItemsCount = query.Count();

        var todos = await _context.TodoItems
            //.Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(offset)
            .Take(recordsPerPage)
            .Select(t => new TodoDto
            {
                CreatedAt = t.CreatedAt.ToString("MM/dd/yyyy"),
                Title = t.Title!,
                IsCompleted = t.IsCompleted,
                TodoItemId = t.TodoItemId
            }).AsNoTracking()
            .ToListAsync(cancellationToken);

        return (todos, totalItemsCount);
    }

    public async Task DeleteAsync(TodoItem todoToDelete, CancellationToken cancellationToken)
    {
        _context.TodoItems.Remove(todoToDelete);
        await _context.SaveChangesAsync(cancellationToken);

    }

    public async Task<TodoItem> UpdateAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        var updatedTodoItem = _context.TodoItems.Update(todo);
        await _context.SaveChangesAsync();
        return updatedTodoItem.Entity;
    }


}
