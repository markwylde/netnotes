using NetNotes.Blazor.Models;

namespace NetNotes.Blazor.Services;

public class AppState
{
    public string Token { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);

    public event Action? OnChange;

    public void SetSession(AuthSession session)
    {
        Token = session.Token;
        Email = session.Email;
        NotifyStateChanged();
    }

    public void ClearSession()
    {
        Token = string.Empty;
        Email = string.Empty;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
