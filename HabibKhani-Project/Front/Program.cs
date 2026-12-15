using Front;
using Front.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

string configuredApiUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7285/";
string hostBase = builder.HostEnvironment.BaseAddress;

// If launched using the HTTP local profile on port 5210, match the HTTP API profile on port 5282 automatically.
if (hostBase.StartsWith("http://localhost:5210", StringComparison.OrdinalIgnoreCase) &&
    string.Equals(configuredApiUrl.TrimEnd('/'), "https://localhost:7285", StringComparison.OrdinalIgnoreCase))
{
    configuredApiUrl = "http://localhost:5282/";
}

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<JwtAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<CompareService>();

builder.Services.AddScoped(sp =>
{
    LocalStorageService storage = sp.GetRequiredService<LocalStorageService>();
    AuthHeaderHandler handler = new(storage)
    {
        InnerHandler = new HttpClientHandler()
    };

    return new HttpClient(handler)
    {
        BaseAddress = new Uri(configuredApiUrl)
    };
});

builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
