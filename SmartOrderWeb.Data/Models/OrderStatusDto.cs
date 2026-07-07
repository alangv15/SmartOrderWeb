namespace SmartOrderWeb.Data.Models;

public sealed class OrderStatusDto
{
    public string OrderStatusCode { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public bool IsActive { get; set; }
}
