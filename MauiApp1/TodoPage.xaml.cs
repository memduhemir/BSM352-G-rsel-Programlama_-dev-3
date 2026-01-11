using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class TodoPage : ContentPage
{
    private readonly TodoService _todoService;
    public ObservableCollection<TodoItem> Todos { get; set; } = new();

    public TodoPage(TodoService todoService)
    {
        InitializeComponent();
        _todoService = todoService;
        todoList.ItemsSource = Todos;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTodosAsync();
    }

    private async Task LoadTodosAsync()
    {
        var items = await _todoService.GetTodosAsync();
        Todos.Clear();
        foreach (var item in items)
        {
            Todos.Add(item);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(TodoDetailPage));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TodoItem item)
        {
            await Shell.Current.GoToAsync($"{nameof(TodoDetailPage)}?id={item.Id}");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TodoItem item)
        {
            bool answer = await DisplayAlert("Silinsin mi?", $"'{item.Title}' görevi silinecek. Emin misiniz?", "Evet", "Hayır");
            if (answer)
            {
                await _todoService.DeleteTodoAsync(item.Id);
                Todos.Remove(item);
            }
        }
    }
}
