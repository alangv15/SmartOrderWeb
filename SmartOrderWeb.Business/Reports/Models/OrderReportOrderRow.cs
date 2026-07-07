namespace SmartOrderWeb.Business.Reports.Models;

public sealed class OrderReportOrderRow
{
    public int Folio { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime? ProductionStart { get; set; }
    public DateTime? ProductionEnd { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string OrderStatusCode { get; set; } = string.Empty;
    public string OrderStatusName { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public int Pieces { get; set; }
    public string? Comments { get; set; }
    public IReadOnlyList<OrderReportOrderItemRow> Items { get; set; } = Array.Empty<OrderReportOrderItemRow>();
}
