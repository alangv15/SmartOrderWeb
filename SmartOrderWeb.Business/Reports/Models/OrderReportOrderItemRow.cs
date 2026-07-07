namespace SmartOrderWeb.Business.Reports.Models;

public sealed class OrderReportOrderItemRow
{
    public string CategoryName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
