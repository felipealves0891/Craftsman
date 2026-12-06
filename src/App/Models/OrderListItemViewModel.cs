using System.Diagnostics.CodeAnalysis;
namespace Craftsman.App.Models;

[ExcludeFromCodeCoverage]
public sealed record OrderListItemViewModel(
    Guid Id,
    string Source,
    string ExternalOrderId,
    string? CustomerName,
    decimal NetTotalAmount,
    string Status,
    int ItemCount,
    DateTimeOffset CreatedAt,
    DateOnly? ShippingDate);
