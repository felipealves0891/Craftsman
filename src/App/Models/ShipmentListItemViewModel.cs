using System.Diagnostics.CodeAnalysis;
namespace Craftsman.App.Models;

[ExcludeFromCodeCoverage]
public sealed record ShipmentListItemViewModel(
    Guid Id,
    Guid OrderId,
    string? CustomerName,
    string? TrackingCode,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ShippedAt,
    DateTimeOffset? DeliveredAt);
