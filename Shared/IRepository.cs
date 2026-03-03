using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Shared;

public interface IRepository
{
    Task<Guid> CreateAsync(TodoItem TodoItem, CancellationToken cancellationToken);
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken? cancellationToken);
    Task<(List<TodoDto>? Items, int TotalCount)> GetPaginatedTodoItemsAsync(int offset, string userId, CancellationToken cancellationToken);
    Task<List<TodoItem>> GetTodoItemsAsync(string userId, CancellationToken cancellationToken);
    Task<TodoItem> UpdateAsync(TodoItem todo, CancellationToken cancellationToken);
    Task DeleteAsync(TodoItem TodoItem, CancellationToken cancellationToken);
}



public sealed class User : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    // public List<TodoItem> Todos { get; set; } = new List<TodoItem>();
    public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();


}

public sealed class RefreshToken
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public DateTime Created { get; set; }
    public DateTime? Revoked { get; set; }
    public bool IsActive => Revoked == null && !IsExpired;
    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }
}


public class TodoItem
{
    public TodoItem()
    {
        TodoItemId = Guid.NewGuid();
    }

    [Key]
    public Guid TodoItemId { get; set; }
    [Required(ErrorMessage = "The title field is required")]
    public string? Title { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsCompleted { get; set; } = false;

    //public string UserId { get; set; } = string.Empty;

    //public User? User { get; set; }
}

//public class TodoItemDto
//{
//    public Guid TodoItemId { get; set; }
//    [Required(ErrorMessage = "The title field is required")]
//    public string? Title { get; set; }

//    public DateTime CreatedAt { get; set; } = DateTime.Now;

//    public bool IsCompleted { get; set; } = false;


//}