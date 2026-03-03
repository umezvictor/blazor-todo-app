using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Shared;

namespace WebUI.Client.Pages;
public partial class Todos
{
    public TodoItem TodoItem { get; set; } = new TodoItem();
    List<TodoItem>? todos;
    bool ShowModalDialog = false;

    private EditContext? editContext;


    protected override async Task OnInitializedAsync()
    {
        todos = await Repository.GetTodoItemsAsync("", CancellationToken.None);
        if (todos != null)
        {
            TodoState.TodoItem = null;
            TodoState.TodoItems = todos;
            TodoState.SaveStateToStorage(JSRuntime);
            StateHasChanged();
        }

    }

    private void ShowModal()
    {
        ShowModalDialog = true;
    }

    private void HideModal()
    {
        ShowModalDialog = false;
    }

    async Task AddTodoAsync()
    {
        var createdId = await Repository.CreateAsync(TodoItem, CancellationToken.None);
        todos = await Repository.GetTodoItemsAsync("", CancellationToken.None);
        TodoState.TodoItems = todos;
        TodoItem = new TodoItem();
        HideModal();
        StateHasChanged();
    }

    async Task DeleteTodoAsync(string Id)
    {
        bool confirmed = await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to delete this item?");
        if (confirmed)
        {

            var todoItem = await Repository.GetByIdAsync(Guid.Parse(Id), CancellationToken.None);
            if (todoItem != null)
            {
                await Repository.DeleteAsync(todoItem, CancellationToken.None);
                todos = await Repository.GetTodoItemsAsync("", CancellationToken.None);
                if (todos != null)
                {
                    TodoState.TodoItems = todos;
                    TodoState.SaveStateToStorage(JSRuntime);
                    StateHasChanged();
                }

            }
        }

    }

    [CascadingParameter]
    public Theme Theme { get; set; } = new Theme();
}
