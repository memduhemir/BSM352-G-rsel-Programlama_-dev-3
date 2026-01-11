using MauiApp1.Services;

namespace MauiApp1;

[QueryProperty(nameof(TodoItemId), "id")]
public partial class TodoDetailPage : ContentPage
{
    private readonly TodoService _todoService;
    private TodoItem _todoItem;
    
    // Navigasyon Panelinden ID çekme
    public string TodoItemId
    {
        set
        {
            LoadTodoItem(value);
        }
    }

    public TodoDetailPage(TodoService todoService)
    {
        InitializeComponent();
        _todoService = todoService;
    }

    private async void LoadTodoItem(string id)
    {
        if (string.IsNullOrEmpty(id)) return;

        var todos = await _todoService.GetTodosAsync();
        _todoItem = todos.FirstOrDefault(t => t.Id == id);

        if (_todoItem != null)
        {
            TitleEntry.Text = _todoItem.Title;
            DetailEditor.Text = _todoItem.Detail;
            TaskDatePicker.Date = _todoItem.Date;
            TaskTimePicker.Time = _todoItem.Time;
            IsDoneSwitch.IsToggled = _todoItem.IsDone;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen bir başlık giriniz.", "Tamam");
            return;
        }

        try
        {
            if (_todoItem != null)
            {
                // Düzenleme modu
                _todoItem.Title = TitleEntry.Text;
                _todoItem.Detail = DetailEditor.Text;
                _todoItem.Date = TaskDatePicker.Date ?? DateTime.Now;
                _todoItem.Time = TaskTimePicker.Time ?? TimeSpan.Zero;
                _todoItem.IsDone = IsDoneSwitch.IsToggled;
                
                await _todoService.UpdateTodoAsync(_todoItem);
            }
            else
            {
                // Yeni Görev
                var newItem = new TodoItem
                {
                    Title = TitleEntry.Text,
                    Detail = DetailEditor.Text,
                    Date = TaskDatePicker.Date ?? DateTime.Now,
                    Time = TaskTimePicker.Time ?? TimeSpan.Zero,
                    IsDone = IsDoneSwitch.IsToggled
                };
                await _todoService.AddTodoAsync(newItem);
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Kayıt Hatası", $"Görev kaydedilirken bir hata oluştu:\n{ex.Message}", "Tamam");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
