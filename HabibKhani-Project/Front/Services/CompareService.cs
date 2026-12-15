namespace Front.Services;

public class CompareService
{
    public const int MaxCompareItems = 4;
    private const string StorageKey = "masaleh_compare_ids";

    private readonly LocalStorageService _storage;
    private readonly List<int> _ids = new();
    private bool _loaded;

    public CompareService(LocalStorageService storage)
    {
        _storage = storage;
    }

    public IReadOnlyList<int> ProductIds => _ids;
    public int Count => _ids.Count;

    public event Action? OnChange;

    public async Task EnsureLoadedAsync()
    {
        if (_loaded)
        {
            return;
        }

        List<int>? stored = await _storage.GetJsonAsync<List<int>>(StorageKey);
        if (stored is not null)
        {
            _ids.Clear();
            _ids.AddRange(stored.Where(id => id > 0).Distinct().Take(MaxCompareItems));
        }

        _loaded = true;
        OnChange?.Invoke();
    }

    public bool Contains(int productId) => _ids.Contains(productId);

    public async Task<(bool Added, bool LimitReached)> ToggleAsync(int productId)
    {
        await EnsureLoadedAsync();

        if (_ids.Remove(productId))
        {
            await PersistAsync();
            return (false, false);
        }

        if (_ids.Count >= MaxCompareItems)
        {
            return (false, true);
        }

        _ids.Add(productId);
        await PersistAsync();
        return (true, false);
    }

    public async Task RemoveAsync(int productId)
    {
        await EnsureLoadedAsync();
        if (_ids.Remove(productId))
        {
            await PersistAsync();
        }
    }

    public async Task ClearAsync()
    {
        _ids.Clear();
        _loaded = true;
        await _storage.RemoveAsync(StorageKey);
        OnChange?.Invoke();
    }

    private async Task PersistAsync()
    {
        await _storage.SetJsonAsync(StorageKey, _ids);
        OnChange?.Invoke();
    }
}
