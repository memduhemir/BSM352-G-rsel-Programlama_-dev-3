using Firebase.Database;
using Firebase.Database.Query;
using System.Text.Json;

namespace MauiApp1.Services;

public class TodoService
{
    private readonly AuthService _authService;
    private readonly FirebaseClient _firebaseClient;
    private const string FIREBASE_URL = "https://mauiapp-9ad0c-default-rtdb.europe-west1.firebasedatabase.app/";

    public TodoService(AuthService authService)
    {
        _authService = authService;
        _firebaseClient = new FirebaseClient(FIREBASE_URL, new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult(_authService.CurrentAuthToken)
        });
    }

    private string GetUserTodosPath()
    {
        if (string.IsNullOrEmpty(App.UserId))
            throw new Exception("User is not authenticated");
            
        return $"users/{App.UserId}/todos";
    }

    public async Task<List<TodoItem>> GetTodosAsync()
    {
        try
        {
            var items = await _firebaseClient
                .Child(GetUserTodosPath())
                .OnceAsync<TodoItem>();

            return items.Select(item => 
            {
                var todo = item.Object;
                todo.Id = item.Key; // Use Firebase Key as ID
                return todo;
            }).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading todos from Firebase: {ex.Message}");
            return new List<TodoItem>();
        }
    }

    public async Task AddTodoAsync(TodoItem item)
    {
        try
        {
            await _firebaseClient
                .Child(GetUserTodosPath())
                .PostAsync(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding todo: {ex.Message}");
        }
    }

    public async Task UpdateTodoAsync(TodoItem item)
    {
        try
        {
            await _firebaseClient
                .Child(GetUserTodosPath())
                .Child(item.Id)
                .PutAsync(item);
        }
        catch (Exception ex)
        {
             Console.WriteLine($"Error updating todo: {ex.Message}");
        }
    }

    public async Task DeleteTodoAsync(string todoId)
    {
        try
        {
            await _firebaseClient
                .Child(GetUserTodosPath())
                .Child(todoId)
                .DeleteAsync();
        }
        catch (Exception ex)
        {
             Console.WriteLine($"Error deleting todo: {ex.Message}");
        }
    }

    // Deprecated but kept for compatibility during refactor if needed (though we will update calls)
    public async Task SaveTodosAsync(List<TodoItem> items)
    {
        // This is not efficient for Firebase, we should use individual Add/Update/Delete.
        // For now, we update the calling code to not use this.
        throw new NotImplementedException("Use Add/Update/Delete methods.");
    }
}

public class TodoItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public TimeSpan Time { get; set; } = DateTime.Now.TimeOfDay;
    public bool IsDone { get; set; }

    public string DisplayDateTime => $"{Date.ToShortDateString()} {Time.ToString(@"hh\:mm")}";
    public Color StatusColor => IsDone ? Color.FromArgb("#4CAF50") : Color.FromArgb("#FFC107");
    public string StatusText => IsDone ? "Tamamlandı" : "Yapılacak";
}
