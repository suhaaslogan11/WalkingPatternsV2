using System.Globalization;
using WalkingPatterns.Api.DTOs;
using WalkingPatterns.Api.Models;

namespace WalkingPatterns.Api.Services;

/// <summary>
/// Calculates totals from the checked-out ProjectDetails aggregates. OrderDetails
/// are editable line items and are not the financial source of truth.
/// </summary>
public static class ProjectTotalCalculator
{
    public static string RoomName(OrderDetails order)
        => order.UtilityName ?? order.UtilityNameOld ?? string.Empty;

    public static List<ModuleSummaryResponse> SummarizeOrders(IEnumerable<OrderDetails> orders)
        => orders
            .GroupBy(RoomName)
            .Select(group =>
            {
                var accessories = group.Sum(order => (decimal)order.AccessoriesTotal);
                var services = group.Sum(order => (decimal)order.AdditionalItemsTotal);
                var total = group.Sum(order => (decimal)order.TotalPrice);

                return new ModuleSummaryResponse
                {
                    ProjectDetailId = group.First().OrderId,
                    RoomName = group.Key,
                    Accessories = accessories,
                    Services = services,
                    Total = total,
                    Woodwork = total - accessories - services
                };
            })
            .ToList();

    public static double CalculateGrandTotal(IEnumerable<OrderDetails> orders)
        => orders.Sum(order => order.TotalPrice);

    public static double CalculateGrandTotal(IEnumerable<ProjectDetails> details)
        => details.Sum(detail => Parse(detail.Total));

    public static double Parse(string? value)
        => double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result
            : 0d;
}
