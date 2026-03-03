using Microsoft.JSInterop;
using Shared;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUI.Client;

public class TodoState
{
    public bool IsLoading { get; set; }
    public bool ShowAddTodoModalDialog { get; private set; } //only code within this class can set this property, any other code can only read it
    public string Error { get; set; } = string.Empty;
    public int TotalCount { get; set; }

    public TodoItem? TodoItem { get; set; } = new TodoItem();
    public List<TodoItem>? TodoItems { get; set; } = new List<TodoItem>();

    [JsonIgnore]
    public IJSRuntime? JSRuntime { get; set; }

    //state management
    public async Task SaveStateToStorage(IJSRuntime jsRuntime)
    {
        var stateAsJson = JsonSerializer.Serialize(this, new JsonSerializerOptions { IncludeFields = true });
        await jsRuntime.InvokeVoidAsync("sessionStorage.setItem", "todoState", stateAsJson);

    }
    public async Task GetStateFromLocalStorage(IJSRuntime jsRuntime)
    {

        var locallyStoredState = await jsRuntime.InvokeAsync<string>("sessionStorage.getItem", "todoState");
        var deserializedState = JsonSerializer.Deserialize<TodoState>(locallyStoredState, new JsonSerializerOptions { IncludeFields = true });
        TodoItem = deserializedState.TodoItem;
    }

    public void ResetTodo()
    {
        TodoItem = null;
        TodoItems = null;
        IsLoading = false;
        Error = string.Empty;
        SaveStateToStorage(JSRuntime!);
    }


}

