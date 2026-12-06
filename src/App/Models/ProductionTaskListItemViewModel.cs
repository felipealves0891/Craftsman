using System.Diagnostics.CodeAnalysis;
using Craftsman.Domain.Production.Entities;

namespace Craftsman.App.Models;

[ExcludeFromCodeCoverage]
public sealed record ProductionTaskListItemViewModel(
    Guid Id,
    Guid OrderId,
    Guid OrderItemId,
    Guid ProductId,
    int Quantity,
    int ProductionDurationHours,
    string Status,
    DateTimeOffset PlannedStartAt,
    DateTimeOffset PlannedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string OrderReference = "",
    string ItemDescription = "",
    string ExternalOrderId = "",
    string ProductName = "")
{
    public bool CanStart => Status == nameof(ProductionTaskStatus.Planned);

    public bool CanComplete => Status == nameof(ProductionTaskStatus.InProduction);

    public bool CanCancel => Status == nameof(ProductionTaskStatus.InProduction);
}
