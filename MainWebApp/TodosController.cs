using MainWebApp.Database;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace MainWebApp;


//[Authorize]
//[EnableRateLimiting(Constants.RateLimitingPolicy)]
[ApiController]
[Route("api/[controller]")]
public class TodosController(TodoRepository todoRepository) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateTodo(TodoItem request, CancellationToken cancellationToken)
    {

        Guid createdTodoId = await todoRepository.CreateAsync(new TodoItem
        {
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false,
            Title = request.Title,

        }, cancellationToken);
        return Ok(createdTodoId);

    }

    [HttpGet]
    public async Task<IActionResult> GetTodos()
    {
        var todos = await todoRepository.GetTodoItemsAsync("", CancellationToken.None);

        if (todos is null)
        {
            return NotFound();
        }

        return Ok(todos);
    }


    [HttpGet("paginated/{offset}")]
    public async Task<IActionResult> GetTodosAsync(int offset)
    {

        var response = new PaginatedTodosResponse();
        var tupleResult = await todoRepository.GetPaginatedTodoItemsAsync(offset, "", CancellationToken.None);

        if (tupleResult.Items == null)
        {
            return NotFound();
        }

        return Ok(new PaginatedTodosResponse { Todos = tupleResult.Items, TotalItemsInDbCount = tupleResult.TotalCount });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTodo(Guid id)
    {
        var todo = await todoRepository.GetByIdAsync(id, CancellationToken.None);
        if (todo == null)
        {
            return NotFound();
        }

        return Ok(todo);
    }



    [HttpPut]
    public async Task<IActionResult> UpdateTodo(UpdateTodoRequest request)
    {
        var todo = await todoRepository.GetByIdAsync(request.TodoItemId, CancellationToken.None);

        if (todo is null)
        {
            return BadRequest();
        }

        todo.Title = request.Title;
        todo.IsCompleted = request.IsCompleted;
        var response = await todoRepository.UpdateAsync(todo, CancellationToken.None);
        return Ok(response);
    }

    //modified this on purpose, not suitable for production
    [HttpPost("delete")]
    public async Task<IActionResult> DeleteTodo(TodoItem todoItem)
    {
        await todoRepository.DeleteAsync(todoItem, CancellationToken.None);
        return Ok();
    }
}


public class UpdateTodoRequest
{
    public Guid TodoItemId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;

}