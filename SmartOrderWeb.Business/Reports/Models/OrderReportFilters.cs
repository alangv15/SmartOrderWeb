namespace SmartOrderWeb.Business.Reports.Models;

public sealed class OrderReportFilters
{
    public DateTime WorkDate { get; set; } = DateTime.Today;
    public string? OrderStatusCode { get; set; }
}
