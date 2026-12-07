using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.ValueObjects;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Aggregates.Internal;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Entities;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;

/// <summary>
/// Aggregate root representing a fleet vehicle.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class Vehicle : AggregateRoot, IAuditableEntity
{
    public int Id { get; private set; }
    public string VinNumber { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public Period ActivePeriod { get; private set; } = null!;
    public int? LastReportId { get; private set; }

    // Auditoría automática (IAuditableEntity)
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Calculated invariant (not persisted): Operational if today is within ActivePeriod; otherwise NeedsService.
    /// </summary>
    public string MaintenanceStatus =>
        ActivePeriod.IsWithinPeriod(DateOnly.FromDateTime(DateTime.UtcNow))
            ? "Operational"
            : "NeedsService";

    /// <summary>
    /// Parameterless constructor required by EF Core.
    /// </summary>
    protected Vehicle() { }

    /// <summary>
    /// Initializes a new Vehicle instance.
    /// </summary>
    public Vehicle(string vinNumber, string model, Period activePeriod)
    {
        VinNumber = vinNumber;
        Model = model;
        ActivePeriod = activePeriod;
        LastReportId = null;
    }

    /// <summary>
    /// Returns false while LastReportId has a value (InProgress state); otherwise true.
    /// </summary>
    public bool IsReadyForInspection() => !LastReportId.HasValue;

    /// <summary>
    /// Updates the last processed telemetry report identifier.
    /// </summary>
    public void UpdateLastReportId(int reportId)
    {
        LastReportId = reportId;
    }
}