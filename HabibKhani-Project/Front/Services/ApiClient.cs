using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Front.Models;

namespace Front.Services;

public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // Auth
    public Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request) =>
        SendAsync<AuthResponse>(() => _http.PostAsJsonAsync("api/auth/login", request, JsonOptions));

    public Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest request) =>
        SendAsync<AuthResponse>(() => _http.PostAsJsonAsync("api/auth/register", new
        {
            request.FullName,
            request.Email,
            request.PhoneNumber,
            request.Password
        }, JsonOptions));

    public Task<ApiResult<UserProfile>> GetProfileAsync() =>
        SendAsync<UserProfile>(() => _http.GetAsync("api/auth/me"));

    public Task<ApiResult<UserProfile>> UpdateProfileAsync(UpdateProfileRequest request) =>
        SendAsync<UserProfile>(() => _http.PutAsJsonAsync("api/auth/me", request, JsonOptions));

    public Task<ApiResult> ChangePasswordAsync(ChangePasswordRequest request) =>
        SendNoDataAsync(() => _http.PostAsJsonAsync("api/auth/change-password", new
        {
            request.CurrentPassword,
            request.NewPassword
        }, JsonOptions));

    // Categories
    public Task<ApiResult<List<CategoryModel>>> GetCategoriesAsync(bool includeInactive = false) =>
        SendAsync<List<CategoryModel>>(() => _http.GetAsync($"api/categories?includeInactive={includeInactive.ToString().ToLowerInvariant()}"));

    public Task<ApiResult<CategoryModel>> CreateCategoryAsync(SaveCategoryRequest request) =>
        SendAsync<CategoryModel>(() => _http.PostAsJsonAsync("api/categories", request, JsonOptions));

    public Task<ApiResult<CategoryModel>> UpdateCategoryAsync(int id, SaveCategoryRequest request) =>
        SendAsync<CategoryModel>(() => _http.PutAsJsonAsync($"api/categories/{id}", request, JsonOptions));

    public Task<ApiResult> DeleteCategoryAsync(int id) =>
        SendNoDataAsync(() => _http.DeleteAsync($"api/categories/{id}"));

    // Products
    public Task<ApiResult<PagedResult<ProductSummaryModel>>> SearchProductsAsync(ProductQuery query)
    {
        List<string> parts = new()
        {
            $"page={query.Page}",
            $"pageSize={query.PageSize}",
            $"sortBy={Uri.EscapeDataString(query.SortBy ?? "newest")}"
        };

        if (!string.IsNullOrWhiteSpace(query.Search))
            parts.Add($"search={Uri.EscapeDataString(query.Search.Trim())}");
        if (query.CategoryId.HasValue && query.CategoryId.Value > 0)
            parts.Add($"categoryId={query.CategoryId.Value}");
        if (!string.IsNullOrWhiteSpace(query.Brand))
            parts.Add($"brand={Uri.EscapeDataString(query.Brand.Trim())}");
        if (query.MinPrice.HasValue)
            parts.Add($"minPrice={query.MinPrice.Value.ToString(CultureInfo.InvariantCulture)}");
        if (query.MaxPrice.HasValue)
            parts.Add($"maxPrice={query.MaxPrice.Value.ToString(CultureInfo.InvariantCulture)}");
        if (query.InStockOnly == true)
            parts.Add("inStockOnly=true");
        if (query.FeaturedOnly == true)
            parts.Add("featuredOnly=true");
        if (query.IncludeInactive)
            parts.Add("includeInactive=true");

        string url = "api/products?" + string.Join("&", parts);
        return SendAsync<PagedResult<ProductSummaryModel>>(() => _http.GetAsync(url));
    }

    public Task<ApiResult<ProductDetailModel>> GetProductByIdAsync(int id) =>
        SendAsync<ProductDetailModel>(() => _http.GetAsync($"api/products/{id}"));

    public Task<ApiResult<List<ProductSummaryModel>>> GetRelatedProductsAsync(int id, int count = 4) =>
        SendAsync<List<ProductSummaryModel>>(() => _http.GetAsync($"api/products/{id}/related?count={count}"));

    public Task<ApiResult<List<ProductDetailModel>>> CompareProductsAsync(IEnumerable<int> ids)
    {
        string joined = string.Join(",", ids);
        return SendAsync<List<ProductDetailModel>>(() => _http.GetAsync($"api/products/compare?ids={Uri.EscapeDataString(joined)}"));
    }

    public Task<ApiResult<List<string>>> GetBrandsAsync() =>
        SendAsync<List<string>>(() => _http.GetAsync("api/products/brands"));

    public Task<ApiResult<ProductDetailModel>> CreateProductAsync(SaveProductRequest request) =>
        SendAsync<ProductDetailModel>(() => _http.PostAsJsonAsync("api/products", request, JsonOptions));

    public Task<ApiResult<ProductDetailModel>> UpdateProductAsync(int id, SaveProductRequest request) =>
        SendAsync<ProductDetailModel>(() => _http.PutAsJsonAsync($"api/products/{id}", request, JsonOptions));

    public Task<ApiResult<ProductSummaryModel>> UpdateInventoryAsync(int id, UpdateInventoryRequest request) =>
        SendAsync<ProductSummaryModel>(() => _http.PatchAsJsonAsync($"api/products/{id}/inventory", request, JsonOptions));

    public Task<ApiResult> DeleteProductAsync(int id) =>
        SendNoDataAsync(() => _http.DeleteAsync($"api/products/{id}"));

    // Orders
    public Task<ApiResult<OrderModel>> CreateOrderAsync(CreateOrderRequest request) =>
        SendAsync<OrderModel>(() => _http.PostAsJsonAsync("api/orders", request, JsonOptions));

    public Task<ApiResult<List<OrderModel>>> GetMyOrdersAsync() =>
        SendAsync<List<OrderModel>>(() => _http.GetAsync("api/orders/my"));

    public Task<ApiResult<List<OrderModel>>> GetAllOrdersAsync(string? status = null)
    {
        string url = string.IsNullOrWhiteSpace(status)
            ? "api/orders"
            : $"api/orders?status={Uri.EscapeDataString(status)}";
        return SendAsync<List<OrderModel>>(() => _http.GetAsync(url));
    }

    public Task<ApiResult<OrderModel>> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request) =>
        SendAsync<OrderModel>(() => _http.PatchAsJsonAsync($"api/orders/{id}/status", request, JsonOptions));

    public Task<ApiResult<OrderModel>> CancelOrderAsync(int id) =>
        SendAsync<OrderModel>(() => _http.PostAsync($"api/orders/{id}/cancel", null));

    // Estimator
    public Task<ApiResult<List<EstimationOperationModel>>> GetEstimationOperationsAsync() =>
        SendAsync<List<EstimationOperationModel>>(() => _http.GetAsync("api/estimator/operations"));

    public Task<ApiResult<EstimateResponse>> CalculateEstimateAsync(EstimateRequest request) =>
        SendAsync<EstimateResponse>(() => _http.PostAsJsonAsync("api/estimator/calculate", request, JsonOptions));

    public Task<ApiResult<List<EstimationRecordModel>>> GetEstimationHistoryAsync() =>
        SendAsync<List<EstimationRecordModel>>(() => _http.GetAsync("api/estimator/history"));

    public Task<ApiResult> DeleteEstimationHistoryAsync(int id) =>
        SendNoDataAsync(() => _http.DeleteAsync($"api/estimator/history/{id}"));

    public Task<ApiResult<List<EstimationFormulaModel>>> GetEstimationFormulasAsync() =>
        SendAsync<List<EstimationFormulaModel>>(() => _http.GetAsync("api/estimator/formulas"));

    public Task<ApiResult<EstimationFormulaModel>> UpdateEstimationFormulaAsync(int id, UpdateEstimationFormulaRequest request) =>
        SendAsync<EstimationFormulaModel>(() => _http.PutAsJsonAsync($"api/estimator/formulas/{id}", request, JsonOptions));

    // Dashboard & Users
    public Task<ApiResult<DashboardSummaryModel>> GetDashboardSummaryAsync() =>
        SendAsync<DashboardSummaryModel>(() => _http.GetAsync("api/dashboard/summary"));

    public Task<ApiResult<List<AdminUserModel>>> GetUsersAsync() =>
        SendAsync<List<AdminUserModel>>(() => _http.GetAsync("api/users"));

    public Task<ApiResult> UpdateUserStatusAsync(int id, bool isActive) =>
        SendNoDataAsync(() => _http.PatchAsJsonAsync($"api/users/{id}/status", new UpdateUserStatusRequest { IsActive = isActive }, JsonOptions));

    private static async Task<ApiResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> call)
    {
        try
        {
            using HttpResponseMessage response = await call();
            if (response.IsSuccessStatusCode)
            {
                T? data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
                if (data is null)
                {
                    return ApiResult<T>.Fail("پاسخ سرور خالی بود.", (int)response.StatusCode);
                }

                return ApiResult<T>.Ok(data, null, (int)response.StatusCode);
            }

            string error = await ExtractErrorMessageAsync(response);
            return ApiResult<T>.Fail(error, (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail("امکان برقراری ارتباط با سرور API وجود ندارد. از اجرای پروژه Api مطمئن شوید.", 0);
        }
        catch (Exception ex)
        {
            return ApiResult<T>.Fail($"خطا در ارتباط با سرور: {ex.Message}", 0);
        }
    }

    private static async Task<ApiResult> SendNoDataAsync(Func<Task<HttpResponseMessage>> call)
    {
        try
        {
            using HttpResponseMessage response = await call();
            if (response.IsSuccessStatusCode)
            {
                string? msg = null;
                try
                {
                    ApiMessageResponse? payload = await response.Content.ReadFromJsonAsync<ApiMessageResponse>(JsonOptions);
                    msg = payload?.Message;
                }
                catch
                {
                    // No JSON body
                }

                return ApiResult.Ok(msg, (int)response.StatusCode);
            }

            string error = await ExtractErrorMessageAsync(response);
            return ApiResult.Fail(error, (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Fail("امکان برقراری ارتباط با سرور API وجود ندارد. از اجرای پروژه Api مطمئن شوید.", 0);
        }
        catch (Exception ex)
        {
            return ApiResult.Fail($"خطا در ارتباط با سرور: {ex.Message}", 0);
        }
    }

    private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response)
    {
        string raw = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(raw);
                JsonElement root = doc.RootElement;
                if (root.TryGetProperty("message", out JsonElement msgProp) && !string.IsNullOrWhiteSpace(msgProp.GetString()))
                {
                    return msgProp.GetString()!;
                }

                if (root.TryGetProperty("errors", out JsonElement errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    StringBuilder sb = new();
                    foreach (JsonProperty field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement item in field.Value.EnumerateArray())
                            {
                                string? txt = item.GetString();
                                if (!string.IsNullOrWhiteSpace(txt))
                                {
                                    if (sb.Length > 0) sb.Append(" | ");
                                    sb.Append(txt);
                                }
                            }
                        }
                    }

                    if (sb.Length > 0)
                    {
                        return sb.ToString();
                    }
                }

                if (root.TryGetProperty("title", out JsonElement titleProp) && !string.IsNullOrWhiteSpace(titleProp.GetString()))
                {
                    return titleProp.GetString()!;
                }
            }
            catch (JsonException)
            {
                // Fall through to status message
            }
        }

        return (int)response.StatusCode switch
        {
            401 => "لطفاً مجدداً وارد حساب کاربری خود شوید.",
            403 => "شما مجوز انجام این عملیات را ندارید.",
            404 => "مورد درخواستی یافت نشد.",
            _ => $"خطای سرور (کد {(int)response.StatusCode})."
        };
    }
}
