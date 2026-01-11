using Firebase.Auth;
using Newtonsoft.Json;

namespace MauiApp1.Services;

public class AuthService
{
    private readonly FirebaseAuthProvider _authProvider;

    public AuthService()
    {
        // API Anahtarı buraya girildi
        _authProvider = new FirebaseAuthProvider(new FirebaseConfig("AIzaSyAMynmrSKGNBC3MTOIjEktnvoeVrD1bZrY"));
    }

    public string CurrentUserId { get; private set; }
    public string CurrentAuthToken { get; private set; }

    public async Task<string> RegisterAsync(string email, string password)
    {
        try
        {
            var auth = await _authProvider.CreateUserWithEmailAndPasswordAsync(email, password);
            CurrentAuthToken = auth.FirebaseToken;
            CurrentUserId = auth.User.LocalId;
            return auth.FirebaseToken;
        }
        catch (FirebaseAuthException ex)
        {
            // Hata mesajını buraya yazabilirsiniz
            throw new Exception($"Registration failed: {ex.Reason}");
        }
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        try
        {
            var auth = await _authProvider.SignInWithEmailAndPasswordAsync(email, password);
             CurrentAuthToken = auth.FirebaseToken;
             CurrentUserId = auth.User.LocalId;
            return auth.FirebaseToken;
        }
        catch (FirebaseAuthException ex)
        {
             throw new Exception($"Login failed: {ex.Reason}");
        }
    }
}
