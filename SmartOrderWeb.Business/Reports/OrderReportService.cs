using SmartOrderWeb.Business.Reports.Models;
using SmartOrderWeb.Data.Models;
using SmartOrderWeb.Data.Services;
using System.Globalization;
using System.Text;

namespace SmartOrderWeb.Business.Reports;

public sealed class OrderReportService
{
    private const string CustomOrderSalesChannelCode = "Order";
    private readonly SmartOrderApiClient _apiClient;
    private readonly TimeZoneInfo _businessTimeZone;

    public OrderReportService(SmartOrderApiClient apiClient, TimeZoneInfo businessTimeZone)
    {
        _apiClient = apiClient;
        _businessTimeZone = businessTimeZone;
    }

    public async Task<IReadOnlyList<OrderStatusDto>> GetOrderStatusesAsync()
    {
        return (await _apiClient.GetOrderStatusesAsync())
            .Where(status => status.IsActive)
            .OrderBy(status => status.DisplayName ?? status.OrderStatusCode)
            .ToList();
    }

    public async Task<OrderReportResult> BuildAsync(OrderReportFilters filters)
    {
        var statuses = (await _apiClient.GetOrderStatusesAsync())
            .ToDictionary(status => status.OrderStatusCode, StringComparer.OrdinalIgnoreCase);
        var customers = (await _apiClient.GetCustomersAsync())
            .ToDictionary(customer => customer.CustomerId);
        var products = (await _apiClient.GetProductsAsync())
            .ToDictionary(product => product.ProductId);

        var orderHeaders = (await _apiClient.GetOrdersAsync())
            .Where(order => !order.IsDirectSale)
            .Where(order => string.Equals(order.SalesChannel, CustomOrderSalesChannelCode, StringComparison.OrdinalIgnoreCase))
            .Where(order => IsInPreparationPeriod(order, filters.WorkDate.Date))
            .Where(order => string.IsNullOrWhiteSpace(filters.OrderStatusCode)
                || string.Equals(order.OrderStatusCode, filters.OrderStatusCode, StringComparison.OrdinalIgnoreCase))
            .OrderBy(order => LocalDateTime(order.ProductionStartDate) ?? DateTime.MaxValue)
            .ThenBy(order => LocalDateTime(order.DeliveryDate) ?? DateTime.MaxValue)
            .ThenBy(order => order.OrderId)
            .ToList();

        var detailedOrders = new List<OrderDto>();
        foreach (var order in orderHeaders)
        {
            detailedOrders.Add(await _apiClient.GetOrderByIdAsync(order.OrderId) ?? order);
        }

        var rows = detailedOrders.Select(order => ToOrderRow(order, customers, statuses, products)).ToList();
        var productGroups = BuildProductGroups(detailedOrders, products);
        return new OrderReportResult
        {
            WorkDate = filters.WorkDate.Date,
            OrderCount = rows.Count,
            TotalPieces = rows.Sum(row => row.Pieces),
            SourdoughPieces = SumBreadCategory(productGroups, BreadCategory.Sourdough),
            WholeWheatPieces = SumBreadCategory(productGroups, BreadCategory.WholeWheat),
            WhiteBreadPieces = SumBreadCategory(productGroups, BreadCategory.White),
            Orders = rows,
            ProductGroups = productGroups
        };
    }

    private OrderReportOrderRow ToOrderRow(
        OrderDto order,
        IReadOnlyDictionary<int, CustomerDto> customers,
        IReadOnlyDictionary<string, OrderStatusDto> statuses,
        IReadOnlyDictionary<int, ProductDto> products)
    {
        var statusName = statuses.TryGetValue(order.OrderStatusCode, out var status)
            ? status.DisplayName ?? status.OrderStatusCode
            : order.OrderStatusCode;
        var items = order.OrderItems
            .Select(item => ToOrderItemRow(item, products))
            .OrderBy(item => item.CategoryName)
            .ThenBy(item => item.ProductName)
            .ToList();

        return new OrderReportOrderRow
        {
            Folio = order.OrderId,
            CustomerName = ResolveCustomerName(order.CustomerId, customers),
            ProductionStart = LocalDateTime(order.ProductionStartDate),
            ProductionEnd = LocalDateTime(order.ProductionEndDate),
            DeliveryDate = LocalDateTime(order.DeliveryDate),
            OrderStatusCode = order.OrderStatusCode,
            OrderStatusName = statusName,
            PaymentMethod = order.PaymentMethod,
            Pieces = order.Pieces,
            Comments = order.Comments,
            Items = items
        };
    }

    private static OrderReportOrderItemRow ToOrderItemRow(
        OrderItemDto item,
        IReadOnlyDictionary<int, ProductDto> products)
    {
        products.TryGetValue(item.ProductId, out var product);

        return new OrderReportOrderItemRow
        {
            CategoryName = product?.CategoryName ?? string.Empty,
            ProductName = product?.Name ?? $"Producto #{item.ProductId}",
            Quantity = item.Quantity
        };
    }

    private IReadOnlyList<OrderReportProductGroup> BuildProductGroups(
        IEnumerable<OrderDto> orders,
        IReadOnlyDictionary<int, ProductDto> products)
    {
        return orders
            .SelectMany(order => order.OrderItems)
            .GroupBy(item => item.ProductId)
            .Select(group =>
            {
                products.TryGetValue(group.Key, out var product);
                return new OrderReportProductGroup
                {
                    ProductId = group.Key,
                    ProductName = product?.Name ?? $"Producto #{group.Key}",
                    CategoryName = product?.CategoryName ?? string.Empty,
                    Quantity = group.Sum(item => item.Quantity)
                };
            })
            .OrderBy(group => group.CategoryName)
            .ThenBy(group => group.ProductName)
            .ToList();
    }

    private bool IsInPreparationPeriod(OrderDto order, DateTime selectedDate)
    {
        var start = LocalDate(order.ProductionStartDate)
            ?? LocalDate(order.DeliveryDate)
            ?? LocalDate(order.CreatedAt);
        var end = LocalDate(order.ProductionEndDate)
            ?? start;

        if (!start.HasValue || !end.HasValue)
        {
            return false;
        }

        return selectedDate >= start.Value.Date && selectedDate <= end.Value.Date;
    }

    private string ResolveCustomerName(int? customerId, IReadOnlyDictionary<int, CustomerDto> customers)
    {
        return customerId.HasValue && customers.TryGetValue(customerId.Value, out var customer)
            ? customer.FullName.Trim()
            : "Cliente general";
    }

    private DateTime? LocalDateTime(DateTime? utcDateTime)
    {
        if (!utcDateTime.HasValue)
        {
            return null;
        }

        var utc = utcDateTime.Value.Kind switch
        {
            DateTimeKind.Utc => utcDateTime.Value,
            DateTimeKind.Local => utcDateTime.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(utcDateTime.Value, DateTimeKind.Utc)
        };

        return TimeZoneInfo.ConvertTimeFromUtc(utc, _businessTimeZone);
    }

    private DateTime? LocalDate(DateTime? utcDateTime)
    {
        return LocalDateTime(utcDateTime)?.Date;
    }

    private static int SumBreadCategory(IEnumerable<OrderReportProductGroup> productGroups, BreadCategory category)
    {
        return productGroups
            .Where(group => MatchesBreadCategory(group.CategoryName, category))
            .Sum(group => group.Quantity);
    }

    private static bool MatchesBreadCategory(string categoryName, BreadCategory category)
    {
        var normalized = NormalizeCategory(categoryName);

        return category switch
        {
            BreadCategory.Sourdough => normalized.Contains("masa madre", StringComparison.OrdinalIgnoreCase),
            BreadCategory.WholeWheat => normalized.Contains("integral", StringComparison.OrdinalIgnoreCase),
            BreadCategory.White => normalized.Contains("blanco", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains("blancos", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static string NormalizeCategory(string value)
    {
        var withoutAccents = new string(value
            .Normalize(NormalizationForm.FormD)
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray());

        return withoutAccents
            .Normalize(NormalizationForm.FormC)
            .Trim()
            .ToLowerInvariant();
    }

    private enum BreadCategory
    {
        Sourdough,
        WholeWheat,
        White
    }
}
