namespace SmartOrderWeb.Business.Reports.Models;

public sealed class OrderReportResult
{
    public DateTime WorkDate { get; set; }
    public int OrderCount { get; set; }
    public int TotalPieces { get; set; }
    public int SourdoughPieces { get; set; }
    public int WholeWheatPieces { get; set; }
    public int WhiteBreadPieces { get; set; }
    public IReadOnlyList<OrderReportOrderRow> Orders { get; set; } = Array.Empty<OrderReportOrderRow>();
    public IReadOnlyList<OrderReportProductGroup> ProductGroups { get; set; } = Array.Empty<OrderReportProductGroup>();
}
