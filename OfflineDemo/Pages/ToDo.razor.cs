using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using OfflineDemo.Models;

namespace OfflineDemo.Pages;

public partial class ToDo
{
    [Inject]
    private ILocalStorageService LocalStorage { get; set; }
    private List<TodoModel> todos;
    private TodoModel newTodo = new();

    protected override async Task OnInitializedAsync()
    {
        todos = await LocalStorage.GetItemAsync<List<TodoModel>>("todos");

        if (todos is null || todos.Count == 0)
        {
            todos = new();
            await LocalStorage.SetItemAsync("todos", todos);
        }
    }

    private async Task AddTodo()
    {
        todos.Add(newTodo);
        newTodo = new();
        await LocalStorage.SetItemAsync("todos", todos);
    }
}