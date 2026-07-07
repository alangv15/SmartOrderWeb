namespace SmartOrderWeb.Data.Models;

public sealed class OrderDto
{
    public int OrderId { get; set; }
    public int BranchId { get; set; }
    public int UserId { get; set; }
    public int? CustomerId { get; set; }
    public int Pieces { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime? ProductionStartDate { get; set; }
    public DateTime? ProductionEndDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string OrderStatusCode { get; set; } = string.Empty;
    public string PaymentStatusCode { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string SalesChannel { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public bool IsDirectSale { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
}
