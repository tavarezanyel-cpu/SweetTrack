using System.Net.Http.Json;
using System.Text.Json;
using BakeryOrderControl.Contracts;

namespace BakeryOrderControl.WinForms.Services;

public class ApiException : Exception
{
    public ApiException(string message) : base(message) { }
}

/// <summary>The only class in the client that talks to the API (HTTP + JSON).</summary>
public class ApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiClient(string baseUrl)
    {
        // UseProxy = false avoids a slow proxy lookup on every call to localhost.
        _http = new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    // ---------- Customers ----------
    public Task<List<CustomerDto>> GetCustomersAsync(string? search = null) =>
        GetAsync<List<CustomerDto>>($"api/customers?search={Uri.EscapeDataString(search ?? string.Empty)}");

    public Task SaveCustomerAsync(CustomerDto c) =>
        c.Id == 0 ? SendAsync(HttpMethod.Post, "api/customers", c)
                  : SendAsync(HttpMethod.Put, $"api/customers/{c.Id}", c);

    public Task DeleteCustomerAsync(int id) => SendAsync(HttpMethod.Delete, $"api/customers/{id}");

    // ---------- Products ----------
    public Task<List<ProductDto>> GetProductsAsync() => GetAsync<List<ProductDto>>("api/products");

    public Task SaveProductAsync(ProductDto p) =>
        p.Id == 0 ? SendAsync(HttpMethod.Post, "api/products", p)
                  : SendAsync(HttpMethod.Put, $"api/products/{p.Id}", p);

    public Task DeleteProductAsync(int id) => SendAsync(HttpMethod.Delete, $"api/products/{id}");

    // ---------- Orders ----------
    public Task<List<OrderDto>> GetOrdersAsync(string? customer = null, DateTime? date = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(customer)) query.Add($"customer={Uri.EscapeDataString(customer)}");
        if (date is not null) query.Add($"date={date.Value:yyyy-MM-dd}");
        var url = query.Count == 0 ? "api/orders" : "api/orders?" + string.Join("&", query);
        return GetAsync<List<OrderDto>>(url);
    }

    public Task<OrderDto> CreateOrderAsync(CreateOrderRequest request) =>
        SendForResultAsync<OrderDto>(HttpMethod.Post, "api/orders", request);

    public Task DeliverOrderAsync(int id) => SendAsync(HttpMethod.Put, $"api/orders/{id}/deliver");
    public Task CancelOrderAsync(int id) => SendAsync(HttpMethod.Put, $"api/orders/{id}/cancel");

    // ---------- Helpers ----------
    private async Task<T> GetAsync<T>(string url)
    {
        try
        {
            using var response = await _http.GetAsync(url);
            await EnsureSuccessAsync(response);
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw NotReachable();
        }
    }

    private async Task SendAsync(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var response = await SendRequestAsync(method, url, body);
            await EnsureSuccessAsync(response);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw NotReachable();
        }
    }

    private async Task<T> SendForResultAsync<T>(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var response = await SendRequestAsync(method, url, body);
            await EnsureSuccessAsync(response);
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw NotReachable();
        }
    }

    private Task<HttpResponseMessage> SendRequestAsync(HttpMethod method, string url, object? body)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body, body.GetType(), options: Json);
        return _http.SendAsync(request);
    }

    private static ApiException NotReachable() =>
        new("Cannot reach the API. Is BakeryOrderControl.Api running?");

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        string message;
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(Json);
            message = error?.Error ?? response.ReasonPhrase ?? "Unknown error";
        }
        catch
        {
            message = response.ReasonPhrase ?? "Unknown error";
        }
        throw new ApiException(message);
    }
}
