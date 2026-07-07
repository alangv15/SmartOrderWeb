using SmartOrderWeb.Data.Models;
using System.Net.Http.Json;

namespace SmartOrderWeb.Data.Services;

public sealed class SmartOrderApiClient
{
    private readonly HttpClient _httpClient;

    public SmartOrderApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<IReadOnlyList<OrderDto>> GetOrdersAsync()
    {
        return GetListAsync<OrderDto>("api/Orders");
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<OrderDto>>($"api/Orders/{orderId}");
        return response?.Success == true ? response.Data : null;
    }

    public async Task<BranchDto?> GetBranchByIdAsync(int branchId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<BranchDto>>($"api/Branches/{branchId}");
        return response?.Success == true ? response.Data : null;
    }

    public Task<IReadOnlyList<OrderStatusDto>> GetOrderStatusesAsync()
    {
        return GetListAsync<OrderStatusDto>("api/OrderStatus");
    }

    public Task<IReadOnlyList<CustomerDto>> GetCustomersAsync()
    {
        return GetListAsync<CustomerDto>("api/Customers");
    }

    public Task<IReadOnlyList<ProductDto>> GetProductsAsync()
    {
        return GetListAsync<ProductDto>("api/Products");
    }

    private async Task<IReadOnlyList<T>> GetListAsync<T>(string requestUri)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<IEnumerable<T>>>(requestUri);
        return response?.Success == true && response.Data != null
            ? response.Data.ToList()
            : Array.Empty<T>();
    }
}
