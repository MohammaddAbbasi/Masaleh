using Front.Helpers;
using Front.Models;

namespace Front.Services;

public class CartService
{
    private const string StorageKey = "masaleh_cart";
    private readonly LocalStorageService _storage;
    private readonly List<CartItemModel> _items = new();
    private bool _loaded;

    public CartService(LocalStorageService storage)
    {
        _storage = storage;
    }

    public IReadOnlyList<CartItemModel> Items => _items;
    public int TotalItemsCount => _items.Count;
    public int TotalQuantity => _items.Sum(i => i.Quantity);
    public decimal SubTotal => _items.Sum(i => i.LineTotal);
    public decimal ShippingCost => _items.Count == 0 || SubTotal >= FormatHelper.FreeShippingThreshold
        ? 0m
        : FormatHelper.StandardShippingCost;
    public decimal GrandTotal => SubTotal + ShippingCost;

    public event Action? OnChange;

    public async Task EnsureLoadedAsync()
    {
        if (_loaded)
        {
            return;
        }

        List<CartItemModel>? stored = await _storage.GetJsonAsync<List<CartItemModel>>(StorageKey);
        if (stored is not null)
        {
            _items.Clear();
            _items.AddRange(stored.Where(i => i.ProductId > 0 && i.Quantity > 0));
        }

        _loaded = true;
        OnChange?.Invoke();
    }

    public async Task<bool> AddItemAsync(ProductSummaryModel product, int quantity = 1)
    {
        await EnsureLoadedAsync();
        if (product.StockQuantity <= 0 || quantity <= 0)
        {
            return false;
        }

        return await AddRawAsync(
            product.Id,
            product.Sku,
            product.Name,
            product.Unit,
            product.Price,
            product.StockQuantity,
            product.ImageUrl,
            quantity);
    }

    public async Task<bool> AddRawAsync(
        int productId,
        string sku,
        string name,
        string unit,
        decimal unitPrice,
        int maxStock,
        string? imageUrl,
        int quantity)
    {
        await EnsureLoadedAsync();
        if (maxStock <= 0 || quantity <= 0)
        {
            return false;
        }

        CartItemModel? existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.UnitPrice = unitPrice;
            existing.MaxStock = maxStock;
            existing.Quantity = Math.Min(maxStock, existing.Quantity + quantity);
        }
        else
        {
            _items.Add(new CartItemModel
            {
                ProductId = productId,
                Sku = sku,
                Name = name,
                Unit = unit,
                UnitPrice = unitPrice,
                MaxStock = maxStock,
                ImageUrl = imageUrl,
                Quantity = Math.Min(maxStock, quantity)
            });
        }

        await PersistAsync();
        return true;
    }

    public async Task UpdateQuantityAsync(int productId, int quantity)
    {
        await EnsureLoadedAsync();
        CartItemModel? existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
        {
            return;
        }

        if (quantity <= 0)
        {
            _items.Remove(existing);
        }
        else
        {
            existing.Quantity = Math.Min(existing.MaxStock > 0 ? existing.MaxStock : quantity, quantity);
        }

        await PersistAsync();
    }

    public async Task RemoveAsync(int productId)
    {
        await EnsureLoadedAsync();
        _items.RemoveAll(i => i.ProductId == productId);
        await PersistAsync();
    }

    public async Task ClearAsync()
    {
        _items.Clear();
        _loaded = true;
        await _storage.RemoveAsync(StorageKey);
        OnChange?.Invoke();
    }

    private async Task PersistAsync()
    {
        await _storage.SetJsonAsync(StorageKey, _items);
        OnChange?.Invoke();
    }
}
