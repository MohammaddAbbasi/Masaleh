namespace Front.Services;

public record ToastMessage(Guid Id, string Text, string Kind);

public class ToastService
{
    private readonly List<ToastMessage> _messages = new();
    public IReadOnlyList<ToastMessage> Messages => _messages;

    public event Action? OnChange;

    public void Success(string text) => Show(text, "success");
    public void Error(string text) => Show(text, "error");
    public void Info(string text) => Show(text, "info");

    private void Show(string text, string kind)
    {
        ToastMessage toast = new(Guid.NewGuid(), text, kind);
        _messages.Add(toast);
        OnChange?.Invoke();
        _ = AutoDismissAsync(toast.Id);
    }

    public void Dismiss(Guid id)
    {
        ToastMessage? found = _messages.FirstOrDefault(m => m.Id == id);
        if (found is not null)
        {
            _messages.Remove(found);
            OnChange?.Invoke();
        }
    }

    private async Task AutoDismissAsync(Guid id)
    {
        await Task.Delay(3800);
        Dismiss(id);
    }
}
