using Shared;
using System.Net.Http.Json;

namespace WebUI.Client;

public class HttpRepository : IRepository
{

    private readonly HttpClient _httpClient;

    public HttpRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Guid> CreateAsync(TodoItem TodoItem, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync("todos", TodoItem, cancellationToken);
        var todoId = await response.Content.ReadFromJsonAsync<Guid>();
        return todoId;
    }



    public async Task DeleteAsync(TodoItem TodoItem, CancellationToken cancellationToken)
    {
        await _httpClient.PostAsJsonAsync("todos/delete", TodoItem, cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken? cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<TodoItem>($"todos/{id}") ?? new();
    }

    public Task<(List<TodoDto>? Items, int TotalCount)> GetPaginatedTodoItemsAsync(int offset, string userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<List<TodoItem>> GetTodoItemsAsync(string userId, CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<TodoItem>>("todos") ?? new();
    }

    public async Task<TodoItem> UpdateAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PutAsJsonAsync("todos", todo, cancellationToken);
        var updatedTodo = await response.Content.ReadFromJsonAsync<TodoItem>();
        return updatedTodo!;
    }
}
